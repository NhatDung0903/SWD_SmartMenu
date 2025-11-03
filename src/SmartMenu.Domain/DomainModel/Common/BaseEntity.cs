using System;

namespace SmartMenu.Domain.DomainModel.Common;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; protected set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; protected set; } = DateTimeOffset.UtcNow;
    public EntityStatus Status { get; protected set; } = EntityStatus.Active;

    public void MarkUpdated() => UpdatedAt = DateTimeOffset.UtcNow;
    public void SetStatus(EntityStatus status)
    {
        Status = status;
        MarkUpdated();
    }
}

public enum EntityStatus
{
    Active = 1,
    Archived = 2,
    Deleted = 3
}
