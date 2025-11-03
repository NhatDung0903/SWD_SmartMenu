using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Auth;

public class User : BaseEntity, IAggregateRoot
{
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public Guid RoleId { get; private set; }
    public Role? Role { get; private set; }
    public DateTimeOffset? LastLogin { get; private set; }
    public bool IsActive { get; private set; } = true;

    public User(string fullName, string email, Guid roleId)
    {
        FullName = fullName;
        Email = email;
        RoleId = roleId;
    }

    public void UpdateProfile(string fullName, string email)
    {
        FullName = fullName;
        Email = email;
        MarkUpdated();
    }

    public void AssignRole(Guid roleId)
    {
        RoleId = roleId;
        MarkUpdated();
    }

    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
        MarkUpdated();
    }

    public void SetLastLogin(DateTimeOffset time)
    {
        LastLogin = time;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        SetStatus(EntityStatus.Archived);
    }

    public void Activate()
    {
        IsActive = true;
        SetStatus(EntityStatus.Active);
    }
}
