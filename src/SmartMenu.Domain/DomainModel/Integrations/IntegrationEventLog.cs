using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Integrations;

public class IntegrationEventLog : BaseEntity, IAggregateRoot
{
    public string SourceSystem { get; private set; } = string.Empty;
    public string EventType { get; private set; } = string.Empty;
    public string PayloadJson { get; private set; } = string.Empty;
    public bool Succeeded { get; private set; }
    public string? ErrorMessage { get; private set; }

    public IntegrationEventLog(string sourceSystem, string eventType, string payloadJson)
    {
        SourceSystem = sourceSystem;
        EventType = eventType;
        PayloadJson = payloadJson;
    }

    public void MarkProcessed(bool succeeded, string? errorMessage)
    {
        Succeeded = succeeded;
        ErrorMessage = errorMessage;
        MarkUpdated();
    }
}
