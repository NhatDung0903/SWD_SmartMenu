using System;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Application.Contracts.Common;

namespace SmartMenu.Infrastructure.Notifications;

public class NotificationService : INotificationService
{
    public Task NotifyPlaylistPublishedAsync(Guid playlistId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task NotifyDeviceUpdateAsync(Guid deviceId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
