using System;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class PublicPlaylistSummaryViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
