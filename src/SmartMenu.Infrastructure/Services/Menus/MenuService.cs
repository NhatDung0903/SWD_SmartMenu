using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMenu.Application.Contracts.Common;
using SmartMenu.Application.Contracts.Menus;
using SmartMenu.Domain.DomainModel.Common;
using SmartMenu.Domain.DomainModel.Menus;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Infrastructure.Services.Menus;

public sealed class MenuService : IMenuService
{
    private readonly SmartMenuDbContext _dbContext;
    private readonly ICurrentUserContext _currentUser;
    private readonly ILogger<MenuService> _logger;

    public MenuService(
        SmartMenuDbContext dbContext,
        ICurrentUserContext currentUser,
        ILogger<MenuService> logger)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Category> CreateCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        ValidateName(name, nameof(name));

        var exists = await _dbContext.Categories
            .AnyAsync(c => c.Name == name, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Category name already exists.");
        }

        var category = new Category(name);
        await _dbContext.Categories.AddAsync(category, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created category {CategoryName} ({CategoryId})", name, category.Id);
        return category;
    }

    public async Task<Category> UpdateCategoryAsync(Guid categoryId, string name, CancellationToken cancellationToken = default)
    {
        ValidateName(name, nameof(name));

        var category = await _dbContext.Categories
            .FirstOrDefaultAsync(c => c.Id == categoryId, cancellationToken)
            ?? throw new InvalidOperationException("Category not found.");

        var conflict = await _dbContext.Categories
            .AnyAsync(c => c.Id != categoryId && c.Name == name, cancellationToken);
        if (conflict)
        {
            throw new InvalidOperationException("Another category already uses this name.");
        }

        category.Rename(name);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated category {CategoryId}", categoryId);
        return category;
    }

    public async Task<Product> CreateProductAsync(string sku, string name, Guid categoryId, decimal price, CancellationToken cancellationToken = default)
    {
        ValidateSku(sku);
        ValidateName(name, nameof(name));
        ValidatePrice(price);

        var category = await _dbContext.Categories
            .FirstOrDefaultAsync(c => c.Id == categoryId, cancellationToken)
            ?? throw new InvalidOperationException("Category not found.");

        var skuExists = await _dbContext.Products.AnyAsync(p => p.Sku == sku, cancellationToken);
        if (skuExists)
        {
            throw new InvalidOperationException("SKU already exists.");
        }

        var product = new Product(sku, name, categoryId);
        product.UpdateDetails(name, string.Empty, price, string.Empty, "{}");
        await _dbContext.Products.AddAsync(product, cancellationToken);
        AddPriceHistory(product.Id, 0m, price);

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Created product {Sku} ({ProductId})", sku, product.Id);
        return product;
    }

    public async Task<Product> UpdateProductAsync(Guid productId, string name, string description, decimal price, string imageUrl, string nutritionJson, CancellationToken cancellationToken = default)
    {
        ValidateName(name, nameof(name));
        ValidatePrice(price);

        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken)
            ?? throw new InvalidOperationException("Product not found.");

        var oldPrice = product.BasePrice;
        product.UpdateDetails(name, description, price, imageUrl ?? string.Empty, string.IsNullOrWhiteSpace(nutritionJson) ? "{}" : nutritionJson);

        if (oldPrice != price)
        {
            AddPriceHistory(product.Id, oldPrice, price);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Updated product {ProductId}", productId);
        return product;
    }

    public async Task BulkImportAsync(Stream csvStream, CancellationToken cancellationToken = default)
    {
        if (csvStream is null)
        {
            throw new ArgumentNullException(nameof(csvStream));
        }

        using var reader = new StreamReader(csvStream, Encoding.UTF8, leaveOpen: true);
        var lineNumber = 0;
        var processed = 0;
        var errors = new List<string>();

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (lineNumber == 1 && line.Contains("sku", StringComparison.OrdinalIgnoreCase))
            {
                continue; // header row
            }

            var columns = line.Split(',', ';');
            if (columns.Length < 4)
            {
                errors.Add($"Line {lineNumber}: not enough columns.");
                continue;
            }

            var sku = columns[0].Trim();
            var name = columns[1].Trim();
            var categoryName = columns[2].Trim();
            var priceText = columns[3].Trim();
            var description = columns.Length > 4 ? columns[4].Trim() : string.Empty;

            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                errors.Add($"Line {lineNumber}: invalid price '{priceText}'.");
                continue;
            }

            try
            {
                var category = await EnsureCategoryAsync(categoryName, cancellationToken);
                var existing = await _dbContext.Products.FirstOrDefaultAsync(p => p.Sku == sku, cancellationToken);
                if (existing is null)
                {
                    var product = new Product(sku, name, category.Id);
                    product.UpdateDetails(name, description, price, string.Empty, "{}");
                    await _dbContext.Products.AddAsync(product, cancellationToken);
                    AddPriceHistory(product.Id, 0m, price);
                }
                else
                {
                    var oldPrice = existing.BasePrice;
                    existing.UpdateDetails(name, description, price, existing.ImageUrl, existing.NutritionJson);
                    existing.SetAvailability(true);
                    if (oldPrice != price)
                    {
                        AddPriceHistory(existing.Id, oldPrice, price);
                    }
                }

                processed++;
            }
            catch (Exception ex)
            {
                errors.Add($"Line {lineNumber}: {WebUtility.HtmlEncode(ex.Message)}");
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        if (errors.Count > 0)
        {
            _logger.LogWarning("Bulk import completed with errors: {Errors}", string.Join("; ", errors));
            throw new InvalidOperationException($"Bulk import completed with errors: {string.Join("; ", errors)}");
        }

        _logger.LogInformation("Bulk import processed {Count} items.", processed);
    }

    private async Task<Category> EnsureCategoryAsync(string name, CancellationToken cancellationToken)
    {
        ValidateName(name, nameof(name));
        var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Name == name, cancellationToken);
        if (category != null)
        {
            return category;
        }

        category = new Category(name);
        await _dbContext.Categories.AddAsync(category, cancellationToken);
        return category;
    }

    private void AddPriceHistory(Guid productId, decimal oldPrice, decimal newPrice)
    {
        var changedBy = _currentUser.UserId;
        var history = new ProductPriceHistory(productId, oldPrice, newPrice, changedBy == Guid.Empty ? Guid.Empty : changedBy);
        _dbContext.ProductPriceHistory.Add(history);
    }

    private static void ValidateName(string value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value is required.", paramName);
        }
    }

    private static void ValidateSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException("SKU is required.", nameof(sku));
        }
    }

    private static void ValidatePrice(decimal price)
    {
        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be non-negative.");
        }
    }
}
