using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Reports;

public class ReportSnapshot : BaseEntity, IAggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string PayloadJson { get; private set; } = string.Empty;
    public DateTimeOffset GeneratedAt { get; private set; } = DateTimeOffset.UtcNow;

    public ReportSnapshot(string name, string payloadJson)
    {
        Name = name;
        PayloadJson = payloadJson;
        GeneratedAt = DateTimeOffset.UtcNow;
    }
}
