using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMenu.Application.Contracts.Common;
using SmartMenu.Application.Contracts.Templates;
using SmartMenu.Domain.DomainModel.Common;
using SmartMenu.Domain.DomainModel.Menus;
using SmartMenu.Domain.DomainModel.Templates;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Infrastructure.Services.Templates;

public sealed class TemplateService : ITemplateService
{
    private readonly SmartMenuDbContext _dbContext;
    private readonly ICurrentUserContext _currentUser;
    private readonly ILogger<TemplateService> _logger;

    public TemplateService(
        SmartMenuDbContext dbContext,
        ICurrentUserContext currentUser,
        ILogger<TemplateService> logger)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<MenuTemplate> CreateTemplateAsync(string name, string layoutJson, string metadataJson, CancellationToken cancellationToken = default)
    {
        ValidateTemplatePayload(name, layoutJson, metadataJson);

        var creatorId = _currentUser.UserId;
        if (creatorId == Guid.Empty)
        {
            throw new InvalidOperationException("Current user context is missing.");
        }

        var duplicate = await _dbContext.MenuTemplates
            .AnyAsync(t => t.Name == name && t.Status != EntityStatus.Archived, cancellationToken);
        if (duplicate)
        {
            throw new InvalidOperationException("Template name already exists.");
        }

        var template = new MenuTemplate(name, layoutJson, metadataJson, creatorId);
        await _dbContext.MenuTemplates.AddAsync(template, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Template {TemplateName} created by {UserId}", name, creatorId);
        return template;
    }

    public async Task<MenuTemplate> UpdateTemplateAsync(Guid templateId, string name, string layoutJson, string metadataJson, CancellationToken cancellationToken = default)
    {
        ValidateTemplatePayload(name, layoutJson, metadataJson);

        var template = await _dbContext.MenuTemplates
            .FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken)
            ?? throw new InvalidOperationException("Template not found.");

        if (template.Status == EntityStatus.Archived)
        {
            throw new InvalidOperationException("Cannot modify an archived template.");
        }

        var nameConflict = await _dbContext.MenuTemplates
            .AnyAsync(t => t.Id != templateId && t.Name == name && t.Status != EntityStatus.Archived, cancellationToken);
        if (nameConflict)
        {
            throw new InvalidOperationException("Another active template already uses this name.");
        }

        template.Update(name, layoutJson, metadataJson);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Template {TemplateId} updated by {UserId}", templateId, _currentUser.UserId);
        return template;
    }

    public async Task ArchiveTemplateAsync(Guid templateId, CancellationToken cancellationToken = default)
    {
        var template = await _dbContext.MenuTemplates
            .Include(t => t.Instances)
            .FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken)
            ?? throw new InvalidOperationException("Template not found.");

        if (template.Status == EntityStatus.Archived)
        {
            return;
        }

        template.SetStatus(EntityStatus.Archived);
        foreach (var instance in template.Instances)
        {
            instance.ChangeState(TemplateInstanceState.Archived);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Template {TemplateId} archived by {UserId}", templateId, _currentUser.UserId);
    }

    public async Task<TemplateInstance> CreateInstanceAsync(Guid templateId, string name, string dataJson, string version, TemplateInstanceState state, CancellationToken cancellationToken = default)
    {
        ValidateInstancePayload(name, dataJson, version);

        var template = await _dbContext.MenuTemplates
            .Include(t => t.Instances)
            .FirstOrDefaultAsync(t => t.Id == templateId, cancellationToken)
            ?? throw new InvalidOperationException("Template not found.");

        if (template.Status == EntityStatus.Archived)
        {
            throw new InvalidOperationException("Cannot create instances for archived template.");
        }

        await ValidateInstanceDataAsync(dataJson, cancellationToken);
        var instance = template.CreateInstance(name, dataJson, version, state);
        await _dbContext.TemplateInstances.AddAsync(instance, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Instance {InstanceId} created for template {TemplateId}", instance.Id, templateId);
        return instance;
    }

    public async Task<TemplateInstance> UpdateInstanceAsync(Guid instanceId, string name, string dataJson, string version, TemplateInstanceState state, CancellationToken cancellationToken = default)
    {
        ValidateInstancePayload(name, dataJson, version);

        var instance = await _dbContext.TemplateInstances
            .Include(i => i.Template)
            .FirstOrDefaultAsync(i => i.Id == instanceId, cancellationToken)
            ?? throw new InvalidOperationException("Template instance not found.");

        if (instance.Template is { Status: EntityStatus.Archived })
        {
            throw new InvalidOperationException("Cannot modify instances of archived template.");
        }

        await ValidateInstanceDataAsync(dataJson, cancellationToken);
        instance.Update(name, dataJson, version);
        instance.ChangeState(state);

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Instance {InstanceId} updated", instanceId);
        return instance;
    }

    public async Task<TemplatePreviewModel> BuildPreviewAsync(Guid instanceId, CancellationToken cancellationToken = default)
    {
        var instance = await _dbContext.TemplateInstances
            .Include(i => i.Template)
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == instanceId, cancellationToken)
            ?? throw new InvalidOperationException("Template instance not found.");

        var skuValues = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(instance.DataJson))
        {
            try
            {
                using var document = JsonDocument.Parse(instance.DataJson);
                CollectSkuValues(document.RootElement, skuValues);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Instance data is not valid JSON.", ex);
            }
        }

        var products = skuValues.Count == 0
            ? new List<TemplatePreviewProduct>()
            : await _dbContext.Products
                .Where(p => skuValues.Contains(p.Sku))
                .AsNoTracking()
                .Select(p => new TemplatePreviewProduct(
                    p.Id,
                    p.Sku,
                    p.Name,
                    p.BasePrice,
                    p.Description,
                    p.ImageUrl,
                    p.Availability))
                .ToListAsync(cancellationToken);

        return new TemplatePreviewModel(
            instance.TemplateId,
            instance.Id,
            instance.Template?.LayoutJson ?? string.Empty,
            instance.DataJson,
            products);
    }

    private static void ValidateTemplatePayload(string name, string layoutJson, string metadataJson)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Template name must be provided.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(layoutJson))
        {
            throw new ArgumentException("Layout JSON must be provided.", nameof(layoutJson));
        }

        if (string.IsNullOrWhiteSpace(metadataJson))
        {
            throw new ArgumentException("Metadata JSON must be provided.", nameof(metadataJson));
        }
    }

    private static void ValidateInstancePayload(string name, string dataJson, string version)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Instance name must be provided.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(dataJson))
        {
            throw new ArgumentException("Instance data must be provided.", nameof(dataJson));
        }

        if (string.IsNullOrWhiteSpace(version))
        {
            throw new ArgumentException("Instance version must be provided.", nameof(version));
        }
    }

    private async Task ValidateInstanceDataAsync(string dataJson, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(dataJson))
        {
            return;
        }

        try
        {
            using var document = JsonDocument.Parse(dataJson);
            var skuValues = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            CollectSkuValues(document.RootElement, skuValues);

            if (skuValues.Count == 0)
            {
                return;
            }

            var foundSkus = await _dbContext.Products
                .Where(p => skuValues.Contains(p.Sku))
                .Select(p => p.Sku)
                .ToListAsync(cancellationToken);

            if (foundSkus.Count != skuValues.Count)
            {
                var foundSet = new HashSet<string>(foundSkus, StringComparer.OrdinalIgnoreCase);
                var missing = skuValues.Where(sku => !foundSet.Contains(sku)).ToArray();
                if (missing.Length > 0)
                {
                    throw new InvalidOperationException($"Referenced SKU(s) not found: {string.Join(", ", missing)}");
                }
            }
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("Instance data is not valid JSON.", ex);
        }
    }

    private static void CollectSkuValues(JsonElement element, ISet<string> accumulator)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    if (string.Equals(property.Name, "sku", StringComparison.OrdinalIgnoreCase) &&
                        property.Value.ValueKind == JsonValueKind.String)
                    {
                        var sku = property.Value.GetString();
                        if (!string.IsNullOrWhiteSpace(sku))
                        {
                            accumulator.Add(sku);
                        }
                    }
                    else
                    {
                        CollectSkuValues(property.Value, accumulator);
                    }
                }
                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    CollectSkuValues(item, accumulator);
                }
                break;
        }
    }
}
