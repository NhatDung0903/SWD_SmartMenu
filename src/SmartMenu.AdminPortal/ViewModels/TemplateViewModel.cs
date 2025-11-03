using System;
using System.Text.Json.Serialization;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class TemplateViewModel
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("layoutJson")]
    public string LayoutJson { get; set; } = string.Empty;

    [JsonPropertyName("metadataJson")]
    public string MetadataJson { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonPropertyName("updatedAt")]
    public DateTimeOffset UpdatedAt { get; set; }
}
