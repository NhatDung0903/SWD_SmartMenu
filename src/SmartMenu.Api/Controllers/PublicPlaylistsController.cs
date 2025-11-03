using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMenu.Api.Models.Public;
using SmartMenu.Application.Contracts.Templates;
using SmartMenu.Domain.DomainModel.Playlists;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Api.Controllers;

[ApiController]
[Route("api/public/playlists")]
[AllowAnonymous]
public sealed class PublicPlaylistsController : ControllerBase
{
    private readonly SmartMenuDbContext _dbContext;
    private readonly ITemplateService _templateService;
    private readonly ILogger<PublicPlaylistsController> _logger;

    public PublicPlaylistsController(SmartMenuDbContext dbContext, ITemplateService templateService, ILogger<PublicPlaylistsController> logger)
    {
        _dbContext = dbContext;
        _templateService = templateService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PublicPlaylistSummary>>> GetAsync(CancellationToken cancellationToken)
    {
        var playlists = await _dbContext.Playlists
            .AsNoTracking()
            .Where(p => p.LifecycleStatus == PlaylistStatus.Published)
            .OrderBy(p => p.Name)
            .Select(p => new PublicPlaylistSummary(p.Id, p.Name, p.Description))
            .ToListAsync(cancellationToken);

        return Ok(playlists);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PublicPlaylistDetailResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var playlist = await _dbContext.Playlists
            .Include(p => p.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (playlist is null || playlist.LifecycleStatus != PlaylistStatus.Published)
        {
            return NotFound();
        }

        var products = new List<PublicPlaylistProductResponse>();
        var seenProducts = new HashSet<Guid>();

        foreach (var item in playlist.Items.OrderBy(i => i.DisplayOrder))
        {
            try
            {
                var preview = await _templateService.BuildPreviewAsync(item.TemplateInstanceId, cancellationToken);
                foreach (var product in preview.Products)
                {
                    if (seenProducts.Add(product.ProductId))
                    {
                        products.Add(new PublicPlaylistProductResponse(
                            product.ProductId,
                            product.Sku,
                            product.Name,
                            product.Price,
                            product.Description,
                            product.ImageUrl,
                            product.Availability));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Unable to build public preview for template instance {TemplateInstanceId}", item.TemplateInstanceId);
            }
        }

        return Ok(new PublicPlaylistDetailResponse(
            playlist.Id,
            playlist.Name,
            playlist.Description,
            products));
    }
}
