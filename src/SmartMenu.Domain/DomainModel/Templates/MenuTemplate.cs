using System.Collections.Generic;
using SmartMenu.Domain.DomainModel.Auth;
using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Templates;

public class MenuTemplate : BaseEntity, IAggregateRoot
{
    private readonly List<TemplateInstance> _instances = new();

    public string Name { get; private set; } = string.Empty;
    public string LayoutJson { get; private set; } = string.Empty;
    public string MetadataJson { get; private set; } = string.Empty;
    public Guid CreatedByUserId { get; private set; }
    public User? CreatedBy { get; private set; }
    public IReadOnlyCollection<TemplateInstance> Instances => _instances.AsReadOnly();

    public MenuTemplate(string name, string layoutJson, string metadataJson, Guid createdByUserId)
    {
        Name = name;
        LayoutJson = layoutJson;
        MetadataJson = metadataJson;
        CreatedByUserId = createdByUserId;
    }

    public void Update(string name, string layoutJson, string metadataJson)
    {
        Name = name;
        LayoutJson = layoutJson;
        MetadataJson = metadataJson;
        MarkUpdated();
    }

    public TemplateInstance CreateInstance(string instanceName, string dataJson, string version, TemplateInstanceState state)
    {
        var instance = new TemplateInstance(Id, instanceName, dataJson, version, state);
        _instances.Add(instance);
        MarkUpdated();
        return instance;
    }
}
