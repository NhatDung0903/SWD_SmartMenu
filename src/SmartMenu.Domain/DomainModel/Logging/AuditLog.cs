using SmartMenu.Domain.DomainModel.Auth;
using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Logging;

public class AuditLog : BaseEntity, IAggregateRoot
{
    public Guid ActorId { get; private set; }
    public User? Actor { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string EntityType { get; private set; } = string.Empty;
    public Guid? EntityId { get; private set; }
    public string Severity { get; private set; } = "INFO";
    public string DetailsJson { get; private set; } = "{}";

    public AuditLog(Guid actorId, string action, string entityType, Guid? entityId, string severity, string detailsJson)
    {
        ActorId = actorId;
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        Severity = severity;
        DetailsJson = detailsJson;
    }
}
