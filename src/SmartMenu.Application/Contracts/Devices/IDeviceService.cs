using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Devices;

namespace SmartMenu.Application.Contracts.Devices;

public interface IDeviceService
{
    Task<Device> RegisterDeviceAsync(Guid storeId, string identifier, CancellationToken cancellationToken = default);
    Task<Device> UpdateStatusAsync(Guid deviceId, DeviceStatus status, CancellationToken cancellationToken = default);
    Task RefreshPairingCodeAsync(Guid deviceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Device>> ListDevicesByStoreAsync(Guid storeId, CancellationToken cancellationToken = default);
}
