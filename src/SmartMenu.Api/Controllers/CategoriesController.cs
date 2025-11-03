using Microsoft.AspNetCore.Authorization;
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
public sealed class CategoriesController : ControllerBase
{
    private readonly IMenuService _menuService;
    private readonly SmartMenuDbContext _dbContext;

    public CategoriesController(IMenuService menuService, SmartMenuDbContext dbContext)
    {
        _menuService = menuService;
        _dbContext = dbContext;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CategoryResponse>>> GetAsync(CancellationToken cancellationToken)
    {
        var categories = await _dbContext.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponse(c.Id, c.Name))
            .ToListAsync(cancellationToken);

        return Ok(categories);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> CreateAsync([FromBody] CategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await _menuService.CreateCategoryAsync(request.Name, cancellationToken);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = category.Id }, new CategoryResponse(category.Id, category.Name));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<CategoryResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var category = await _dbContext.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        return Ok(new CategoryResponse(category.Id, category.Name));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CategoryResponse>> UpdateAsync(Guid id, [FromBody] CategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await _menuService.UpdateCategoryAsync(id, request.Name, cancellationToken);
        return Ok(new CategoryResponse(category.Id, category.Name));
    }
}
