using System;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMenu.Application.Contracts.Common;

public interface INotificationService
{
    Task NotifyPlaylistPublishedAsync(Guid playlistId, CancellationToken cancellationToken = default);
    Task NotifyDeviceUpdateAsync(Guid deviceId, CancellationToken cancellationToken = default);
}
