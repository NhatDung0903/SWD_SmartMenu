using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Application.Contracts.Devices;
using SmartMenu.Domain.DomainModel.Devices;

namespace SmartMenu.Infrastructure.Services.Devices;

public class DeviceService : IDeviceService
{
    public Task<Device> RegisterDeviceAsync(Guid storeId, string identifier, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<Device> UpdateStatusAsync(Guid deviceId, DeviceStatus status, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task RefreshPairingCodeAsync(Guid deviceId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<Device>> ListDevicesByStoreAsync(Guid storeId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
