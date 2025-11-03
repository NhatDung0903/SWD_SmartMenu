using System.ComponentModel.DataAnnotations;

namespace SmartMenu.Api.Models.Menus;

public sealed class CategoryRequest
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;
}
