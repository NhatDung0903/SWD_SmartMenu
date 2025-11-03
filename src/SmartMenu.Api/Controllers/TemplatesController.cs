using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMenu.Api.Models.Templates;
using SmartMenu.Application.Contracts.Templates;
using SmartMenu.Domain.DomainModel.Templates;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator,BrandManager")]
public sealed class TemplatesController : ControllerBase
{
    private readonly ITemplateService _templateService;
    private readonly SmartMenuDbContext _dbContext;

    public TemplatesController(ITemplateService templateService, SmartMenuDbContext dbContext)
    {
        _templateService = templateService;
        _dbContext = dbContext;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<TemplateSummaryResponse>>> GetAsync(CancellationToken cancellationToken)
    {
        var templates = await _dbContext.MenuTemplates
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TemplateSummaryResponse(
                t.Id,
                t.Name,
                t.Status.ToString(),
                t.CreatedAt,
                t.UpdatedAt))
            .ToListAsync(cancellationToken);

        return Ok(templates);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<TemplateDetailResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var template = await _dbContext.MenuTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (template is null)
        {
            return NotFound();
        }

        return Ok(new TemplateDetailResponse(
            template.Id,
            template.Name,
            template.LayoutJson,
            template.MetadataJson,
            template.Status.ToString(),
            template.CreatedByUserId,
            template.CreatedAt,
            template.UpdatedAt));
    }

    [HttpPost]
    public async Task<ActionResult<TemplateDetailResponse>> CreateAsync([FromBody] TemplateRequest request, CancellationToken cancellationToken)
    {
        var template = await _templateService.CreateTemplateAsync(request.Name, request.LayoutJson, request.MetadataJson, cancellationToken);
        template = await _dbContext.MenuTemplates.AsNoTracking().FirstAsync(t => t.Id == template.Id, cancellationToken);

        return CreatedAtAction(nameof(GetByIdAsync), new { id = template.Id }, new TemplateDetailResponse(
            template.Id,
            template.Name,
            template.LayoutJson,
            template.MetadataJson,
            template.Status.ToString(),
            template.CreatedByUserId,
            template.CreatedAt,
            template.UpdatedAt));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TemplateDetailResponse>> UpdateAsync(Guid id, [FromBody] TemplateRequest request, CancellationToken cancellationToken)
    {
        var template = await _templateService.UpdateTemplateAsync(id, request.Name, request.LayoutJson, request.MetadataJson, cancellationToken);
        template = await _dbContext.MenuTemplates.AsNoTracking().FirstAsync(t => t.Id == template.Id, cancellationToken);

        return Ok(new TemplateDetailResponse(
            template.Id,
            template.Name,
            template.LayoutJson,
            template.MetadataJson,
            template.Status.ToString(),
            template.CreatedByUserId,
            template.CreatedAt,
            template.UpdatedAt));
    }

    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> ArchiveAsync(Guid id, CancellationToken cancellationToken)
    {
        await _templateService.ArchiveTemplateAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/instances")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<TemplateInstanceResponse>>> GetInstancesAsync(Guid id, CancellationToken cancellationToken)
    {
        var instances = await _dbContext.TemplateInstances
            .Where(i => i.TemplateId == id)
            .AsNoTracking()
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new TemplateInstanceResponse(
                i.Id,
                i.TemplateId,
                i.Name,
                i.DataJson,
                i.Version,
                i.State.ToString(),
                i.CreatedAt,
                i.UpdatedAt))
            .ToListAsync(cancellationToken);

        return Ok(instances);
    }

    [HttpPost("{id:guid}/instances")]
    public async Task<ActionResult<TemplateInstanceResponse>> CreateInstanceAsync(Guid id, [FromBody] TemplateInstanceRequest request, CancellationToken cancellationToken)
    {
        var state = Enum.Parse<TemplateInstanceState>(request.State, ignoreCase: true);
        var instance = await _templateService.CreateInstanceAsync(id, request.Name, request.DataJson, request.Version, state, cancellationToken);
        instance = await _dbContext.TemplateInstances.AsNoTracking().FirstAsync(i => i.Id == instance.Id, cancellationToken);

        return CreatedAtAction(nameof(GetInstancesAsync), new { id }, new TemplateInstanceResponse(
            instance.Id,
            instance.TemplateId,
            instance.Name,
            instance.DataJson,
            instance.Version,
            instance.State.ToString(),
            instance.CreatedAt,
            instance.UpdatedAt));
    }

    [HttpPut("instances/{instanceId:guid}")]
    public async Task<ActionResult<TemplateInstanceResponse>> UpdateInstanceAsync(Guid instanceId, [FromBody] TemplateInstanceRequest request, CancellationToken cancellationToken)
    {
        var state = Enum.Parse<TemplateInstanceState>(request.State, ignoreCase: true);
        var instance = await _templateService.UpdateInstanceAsync(instanceId, request.Name, request.DataJson, request.Version, state, cancellationToken);
        instance = await _dbContext.TemplateInstances.AsNoTracking().FirstAsync(i => i.Id == instance.Id, cancellationToken);

        return Ok(new TemplateInstanceResponse(
            instance.Id,
            instance.TemplateId,
            instance.Name,
            instance.DataJson,
            instance.Version,
            instance.State.ToString(),
            instance.CreatedAt,
            instance.UpdatedAt));
    }

    [HttpGet("instances/{instanceId:guid}/preview")]
    [AllowAnonymous]
    public async Task<ActionResult<TemplatePreviewModel>> GetPreviewAsync(Guid instanceId, CancellationToken cancellationToken)
    {
        var preview = await _templateService.BuildPreviewAsync(instanceId, cancellationToken);
        return Ok(preview);
    }
}
