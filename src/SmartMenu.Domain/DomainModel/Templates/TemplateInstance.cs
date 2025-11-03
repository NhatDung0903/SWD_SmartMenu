using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Templates;

public class TemplateInstance : BaseEntity
{
    public Guid TemplateId { get; private set; }
    public MenuTemplate? Template { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string DataJson { get; private set; } = string.Empty;
    public string Version { get; private set; } = "1.0";
    public TemplateInstanceState State { get; private set; } = TemplateInstanceState.Draft;

    internal TemplateInstance(Guid templateId, string name, string dataJson, string version, TemplateInstanceState state)
    {
        TemplateId = templateId;
        Name = name;
        DataJson = dataJson;
        Version = version;
        State = state;
    }

    public void Update(string name, string dataJson, string version)
    {
        Name = name;
        DataJson = dataJson;
        Version = version;
        MarkUpdated();
    }

    public void ChangeState(TemplateInstanceState state)
    {
        State = state;
        MarkUpdated();
    }
}

public enum TemplateInstanceState
{
    Draft = 0,
    Ready = 1,
    Approved = 2,
    Archived = 3
}
