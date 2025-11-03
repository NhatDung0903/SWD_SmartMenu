using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Devices;

public class Device : BaseEntity, IAggregateRoot
{
    public Guid StoreId { get; private set; }
    public Store? Store { get; private set; }
    public string Identifier { get; private set; } = string.Empty;
    public DeviceStatus DeviceState { get; private set; } = DeviceStatus.Online;
    public DateTimeOffset? LastSeenAt { get; private set; }
    public string PairingCode { get; private set; } = string.Empty;

    public Device(Guid storeId, string identifier)
    {
        StoreId = storeId;
        Identifier = identifier;
    }

    public void UpdateStatus(DeviceStatus status, DateTimeOffset? lastSeen = null)
    {
        DeviceState = status;
        LastSeenAt = lastSeen ?? DateTimeOffset.UtcNow;
        MarkUpdated();
    }

    public void RefreshPairingCode(string code)
    {
        PairingCode = code;
        MarkUpdated();
    }
}

public enum DeviceStatus
{
    Online = 1,
    Offline = 2,
    Maintenance = 3
}
