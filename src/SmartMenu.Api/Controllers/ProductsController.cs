using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMenu.Api.Models.Menus;
using SmartMenu.Application.Contracts.Menus;
using SmartMenu.Domain.DomainModel.Menus;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator,BrandManager")]
public sealed class ProductsController : ControllerBase
{
    private readonly IMenuService _menuService;
    private readonly SmartMenuDbContext _dbContext;

    public ProductsController(IMenuService menuService, SmartMenuDbContext dbContext)
    {
        _menuService = menuService;
        _dbContext = dbContext;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAsync([FromQuery] Guid? categoryId, CancellationToken cancellationToken)
    {
        var query = _dbContext.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        var products = await query
            .Select(p => new ProductResponse(
                p.Id,
                p.Sku,
                p.Name,
                p.Description,
                p.BasePrice,
                p.ImageUrl,
                p.NutritionJson,
                p.CategoryId,
                p.Category != null ? p.Category.Name : string.Empty,
                p.Availability))
            .ToListAsync(cancellationToken);

        return Ok(products);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        return Ok(new ProductResponse(
            product.Id,
            product.Sku,
            product.Name,
            product.Description,
            product.BasePrice,
            product.ImageUrl,
            product.NutritionJson,
            product.CategoryId,
            product.Category?.Name ?? string.Empty,
            product.Availability));
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> CreateAsync([FromBody] ProductRequest request, CancellationToken cancellationToken)
    {
        var product = await _menuService.CreateProductAsync(request.Sku, request.Name, request.CategoryId, request.Price, cancellationToken);
        product.UpdateDetails(request.Name, request.Description, request.Price, request.ImageUrl ?? string.Empty, string.IsNullOrWhiteSpace(request.NutritionJson) ? "{}" : request.NutritionJson);
        await _dbContext.SaveChangesAsync(cancellationToken);

        product = await _dbContext.Products.Include(p => p.Category).FirstAsync(p => p.Id == product.Id, cancellationToken);

        return CreatedAtAction(nameof(GetByIdAsync), new { id = product.Id }, Map(product));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> UpdateAsync(Guid id, [FromBody] ProductRequest request, CancellationToken cancellationToken)
    {
        var product = await _menuService.UpdateProductAsync(id, request.Name, request.Description, request.Price, request.ImageUrl ?? string.Empty, string.IsNullOrWhiteSpace(request.NutritionJson) ? "{}" : request.NutritionJson, cancellationToken);
        product = await _dbContext.Products.Include(p => p.Category).FirstAsync(p => p.Id == product.Id, cancellationToken);
        return Ok(Map(product));
    }

    [HttpPost("{id:guid}/availability")]
    public async Task<IActionResult> UpdateAvailabilityAsync(Guid id, [FromBody] bool isAvailable, CancellationToken cancellationToken)
    {
        var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        product.SetAvailability(isAvailable);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/price-history")]
    [Authorize(Roles = "Administrator,BrandManager,StoreStaff")]
    public async Task<ActionResult<IEnumerable<PriceHistoryResponse>>> GetPriceHistoryAsync(Guid id, CancellationToken cancellationToken)
    {
        var history = await _dbContext.ProductPriceHistory
            .Where(h => h.ProductId == id)
            .OrderByDescending(h => h.CreatedAt)
            .Select(h => new PriceHistoryResponse(h.Id, h.OldPrice, h.NewPrice, h.ChangedByUserId, h.CreatedAt))
            .ToListAsync(cancellationToken);

        return Ok(history);
    }

    [HttpPost("import")]
    public async Task<IActionResult> ImportAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("File is required.");
        }

        await using var stream = file.OpenReadStream();
        await _menuService.BulkImportAsync(stream, cancellationToken);
        return Accepted();
    }

    private static ProductResponse Map(Product product)
        => new(
            product.Id,
            product.Sku,
            product.Name,
            product.Description,
            product.BasePrice,
            product.ImageUrl,
            product.NutritionJson,
            product.CategoryId,
            product.Category?.Name ?? string.Empty,
            product.Availability);
}
