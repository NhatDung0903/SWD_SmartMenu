using System.Collections.Generic;
using SmartMenu.Domain.DomainModel.Auth;
using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Devices;

public class Store : BaseEntity, IAggregateRoot
{
    private readonly List<Device> _devices = new();

    public string Name { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public Guid ManagerId { get; private set; }
    public User? Manager { get; private set; }
    public IReadOnlyCollection<Device> Devices => _devices.AsReadOnly();

    public Store(string name, string address, Guid managerId)
    {
        Name = name;
        Address = address;
        ManagerId = managerId;
    }

    public void Update(string name, string address)
    {
        Name = name;
        Address = address;
        MarkUpdated();
    }

    internal void AddDevice(Device device)
    {
        _devices.Add(device);
    }
}
