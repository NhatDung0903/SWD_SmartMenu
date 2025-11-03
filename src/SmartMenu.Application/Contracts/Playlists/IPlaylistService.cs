using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Playlists;

namespace SmartMenu.Application.Contracts.Playlists;

public interface IPlaylistService
{
    Task<Playlist> CreatePlaylistAsync(string name, string description, CancellationToken cancellationToken = default);
    Task<Playlist> UpdatePlaylistAsync(Guid playlistId, string name, string description, CancellationToken cancellationToken = default);
    Task ChangeStatusAsync(Guid playlistId, PlaylistStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlaylistItem>> UpdateItemsAsync(Guid playlistId, IEnumerable<(Guid InstanceId, int Order, int DurationSeconds)> items, CancellationToken cancellationToken = default);
}
