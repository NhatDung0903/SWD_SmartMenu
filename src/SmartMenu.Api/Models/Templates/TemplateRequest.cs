using System.ComponentModel.DataAnnotations;

namespace SmartMenu.Api.Models.Templates;

public sealed class TemplateRequest
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string LayoutJson { get; set; } = string.Empty;

    [Required]
    public string MetadataJson { get; set; } = string.Empty;
}
