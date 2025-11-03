using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMenu.Api.Models.Playlists;
using SmartMenu.Application.Contracts.Playlists;
using SmartMenu.Domain.DomainModel.Playlists;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator,BrandManager")]
public sealed class PlaylistsController : ControllerBase
{
    private readonly IPlaylistService _playlistService;
    private readonly SmartMenuDbContext _dbContext;

    public PlaylistsController(IPlaylistService playlistService, SmartMenuDbContext dbContext)
    {
        _playlistService = playlistService;
        _dbContext = dbContext;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<PlaylistSummaryResponse>>> GetAsync(CancellationToken cancellationToken)
    {
        var playlists = await _dbContext.Playlists
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PlaylistSummaryResponse(
                p.Id,
                p.Name,
                p.LifecycleStatus.ToString(),
                p.CreatedByUserId,
                p.CreatedAt,
                p.UpdatedAt))
            .ToListAsync(cancellationToken);

        return Ok(playlists);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<PlaylistDetailResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var playlist = await _dbContext.Playlists
            .Include(p => p.Items)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (playlist is null)
        {
            return NotFound();
        }

        var items = playlist.Items
            .OrderBy(i => i.DisplayOrder)
            .Select(i => new PlaylistItemResponse(i.Id, i.TemplateInstanceId, i.DisplayOrder, i.DurationSeconds))
            .ToList();

        return Ok(new PlaylistDetailResponse(
            playlist.Id,
            playlist.Name,
            playlist.Description,
            playlist.LifecycleStatus.ToString(),
            playlist.CreatedByUserId,
            playlist.CreatedAt,
            playlist.UpdatedAt,
            items));
    }

    [HttpPost]
    public async Task<ActionResult<PlaylistDetailResponse>> CreateAsync([FromBody] PlaylistRequest request, CancellationToken cancellationToken)
    {
        var playlist = await _playlistService.CreatePlaylistAsync(request.Name, request.Description, cancellationToken);
        playlist = await _dbContext.Playlists.AsNoTracking().FirstAsync(p => p.Id == playlist.Id, cancellationToken);

        return CreatedAtAction(nameof(GetByIdAsync), new { id = playlist.Id }, new PlaylistDetailResponse(
            playlist.Id,
            playlist.Name,
            playlist.Description,
            playlist.LifecycleStatus.ToString(),
            playlist.CreatedByUserId,
            playlist.CreatedAt,
            playlist.UpdatedAt,
            Array.Empty<PlaylistItemResponse>()));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<PlaylistDetailResponse>> UpdateAsync(Guid id, [FromBody] PlaylistRequest request, CancellationToken cancellationToken)
    {
        var playlist = await _playlistService.UpdatePlaylistAsync(id, request.Name, request.Description, cancellationToken);
        playlist = await _dbContext.Playlists.Include(p => p.Items).AsNoTracking().FirstAsync(p => p.Id == playlist.Id, cancellationToken);

        var items = playlist.Items
            .OrderBy(i => i.DisplayOrder)
            .Select(i => new PlaylistItemResponse(i.Id, i.TemplateInstanceId, i.DisplayOrder, i.DurationSeconds))
            .ToList();

        return Ok(new PlaylistDetailResponse(
            playlist.Id,
            playlist.Name,
            playlist.Description,
            playlist.Status.ToString(),
            playlist.CreatedByUserId,
            playlist.CreatedAt,
            playlist.UpdatedAt,
            items));
    }

    [HttpPut("{id:guid}/items")]
    public async Task<ActionResult<IEnumerable<PlaylistItemResponse>>> UpdateItemsAsync(Guid id, [FromBody] PlaylistItemsRequest request, CancellationToken cancellationToken)
    {
        var updated = await _playlistService.UpdateItemsAsync(id, request.Items.Select(i => (i.TemplateInstanceId, i.Order, i.DurationSeconds)), cancellationToken);
        var result = updated
            .Select(i => new PlaylistItemResponse(i.Id, i.TemplateInstanceId, i.DisplayOrder, i.DurationSeconds))
            .ToList();
        return Ok(result);
    }

    [HttpPost("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatusAsync(Guid id, [FromBody] PlaylistStatusRequest request, CancellationToken cancellationToken)
    {
        var status = Enum.Parse<PlaylistStatus>(request.Status, ignoreCase: true);
        await _playlistService.ChangeStatusAsync(id, status, cancellationToken);
        return NoContent();
    }
}
