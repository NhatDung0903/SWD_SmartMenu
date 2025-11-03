using System;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class PublicPlaylistProductViewModel
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool Availability { get; set; }
}
