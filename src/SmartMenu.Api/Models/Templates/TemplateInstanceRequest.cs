using System.ComponentModel.DataAnnotations;

namespace SmartMenu.Api.Models.Templates;

public sealed class TemplateInstanceRequest
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string DataJson { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Version { get; set; } = "1.0";

    [Required]
    [RegularExpression("Draft|Ready|Approved|Archived", ErrorMessage = "Invalid state.")]
    public string State { get; set; } = "Draft";
}
