using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Auth;

public class Role : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string PermissionsJson { get; private set; } = "{}";

    public Role(string name)
    {
        Name = name;
    }

    public void UpdatePermissions(string permissionsJson)
    {
        PermissionsJson = permissionsJson;
        MarkUpdated();
    }
}
