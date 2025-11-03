using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMenu.Application.Contracts.Common;
using SmartMenu.Application.Contracts.Playlists;
using SmartMenu.Domain.DomainModel.Common;
using SmartMenu.Domain.DomainModel.Playlists;
using SmartMenu.Domain.DomainModel.Templates;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Infrastructure.Services.Playlists;

public sealed class PlaylistService : IPlaylistService
{
    private readonly SmartMenuDbContext _dbContext;
    private readonly ICurrentUserContext _currentUser;
    private readonly ILogger<PlaylistService> _logger;

    public PlaylistService(
        SmartMenuDbContext dbContext,
        ICurrentUserContext currentUser,
        ILogger<PlaylistService> logger)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Playlist> CreatePlaylistAsync(string name, string description, CancellationToken cancellationToken = default)
    {
        ValidateName(name);
        var creatorId = _currentUser.UserId;
        if (creatorId == Guid.Empty)
        {
            throw new InvalidOperationException("Current user context is missing.");
        }

        var exists = await _dbContext.Playlists.AnyAsync(p => p.Name == name && p.LifecycleStatus != PlaylistStatus.Archived, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Playlist name already exists.");
        }

        var playlist = new Playlist(name, description ?? string.Empty, creatorId);
        await _dbContext.Playlists.AddAsync(playlist, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Playlist {PlaylistId} created by {UserId}", playlist.Id, creatorId);
        return playlist;
    }

    public async Task<Playlist> UpdatePlaylistAsync(Guid playlistId, string name, string description, CancellationToken cancellationToken = default)
    {
        ValidateName(name);
        var playlist = await _dbContext.Playlists.FirstOrDefaultAsync(p => p.Id == playlistId, cancellationToken)
            ?? throw new InvalidOperationException("Playlist not found.");

        if (playlist.LifecycleStatus == PlaylistStatus.Published)
        {
            throw new InvalidOperationException("Published playlist cannot be edited.");
        }

        var conflict = await _dbContext.Playlists.AnyAsync(p => p.Id != playlistId && p.Name == name && p.LifecycleStatus != PlaylistStatus.Archived, cancellationToken);
        if (conflict)
        {
            throw new InvalidOperationException("Another playlist already uses this name.");
        }

        playlist.Update(name, description ?? string.Empty);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Playlist {PlaylistId} updated", playlistId);
        return playlist;
    }

    public async Task ChangeStatusAsync(Guid playlistId, PlaylistStatus status, CancellationToken cancellationToken = default)
    {
        var playlist = await _dbContext.Playlists.Include(p => p.Items).FirstOrDefaultAsync(p => p.Id == playlistId, cancellationToken)
            ?? throw new InvalidOperationException("Playlist not found.");

        if (status == PlaylistStatus.Published && !playlist.Items.Any())
        {
            throw new InvalidOperationException("Cannot publish an empty playlist.");
        }

        playlist.ChangeStatus(status);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Playlist {PlaylistId} status changed to {Status}", playlistId, status);
    }

    public async Task<IReadOnlyList<PlaylistItem>> UpdateItemsAsync(Guid playlistId, IEnumerable<(Guid InstanceId, int Order, int DurationSeconds)> items, CancellationToken cancellationToken = default)
    {
        var itemList = items?.ToList() ?? new List<(Guid InstanceId, int Order, int DurationSeconds)>();
        if (!itemList.Any())
        {
            throw new InvalidOperationException("Playlist must contain at least one item.");
        }

        if (itemList.Any(i => i.Order <= 0 || i.DurationSeconds <= 0))
        {
            throw new InvalidOperationException("Order and duration must be positive.");
        }

        var duplicateOrder = itemList.GroupBy(i => i.Order).Any(g => g.Count() > 1);
        if (duplicateOrder)
        {
            throw new InvalidOperationException("Display order must be unique per item.");
        }

        var playlist = await _dbContext.Playlists
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == playlistId, cancellationToken)
            ?? throw new InvalidOperationException("Playlist not found.");

        if (playlist.LifecycleStatus == PlaylistStatus.Published)
        {
            throw new InvalidOperationException("Cannot modify items of a published playlist.");
        }

        var instanceIds = itemList.Select(i => i.InstanceId).ToList();
        var instances = await _dbContext.TemplateInstances
            .Where(ti => instanceIds.Contains(ti.Id))
            .Select(ti => new { ti.Id, ti.State })
            .ToListAsync(cancellationToken);

        if (instances.Count != instanceIds.Count)
        {
            var found = instances.Select(i => i.Id).ToHashSet();
            var missing = instanceIds.Where(id => !found.Contains(id)).ToArray();
            throw new InvalidOperationException($"Template instance(s) not found: {string.Join(", ", missing)}");
        }

        if (instances.Any(i => i.State != TemplateInstanceState.Approved))
        {
            throw new InvalidOperationException("All template instances must be approved before adding to a playlist.");
        }

        playlist.ClearItems();
        foreach (var item in itemList.OrderBy(i => i.Order))
        {
            playlist.AddItem(item.InstanceId, item.Order, item.DurationSeconds);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var updated = await _dbContext.PlaylistItems
            .Where(pi => pi.PlaylistId == playlistId)
            .AsNoTracking()
            .OrderBy(pi => pi.DisplayOrder)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Playlist {PlaylistId} items updated", playlistId);
        return updated;
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.", nameof(name));
        }
    }
}
