using System;
using System.ComponentModel.DataAnnotations;

namespace SmartMenu.Api.Models.Menus;

public sealed class ProductRequest
{
    [Required]
    [MaxLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public string NutritionJson { get; set; } = "{}";

    [Required]
    public Guid CategoryId { get; set; }
}
