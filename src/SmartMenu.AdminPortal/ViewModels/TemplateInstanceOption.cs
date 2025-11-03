using System;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class TemplateInstanceOption
{
    public Guid TemplateId { get; set; }
    public string TemplateName { get; set; } = string.Empty;
    public Guid InstanceId { get; set; }
    public string InstanceName { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string DisplayName => $"{TemplateName} - {InstanceName} (v{Version})";
}
