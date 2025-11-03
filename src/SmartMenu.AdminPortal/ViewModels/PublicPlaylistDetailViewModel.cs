using System;
using System.Collections.Generic;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class PublicPlaylistDetailViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IList<PublicPlaylistProductViewModel> Products { get; set; } = new List<PublicPlaylistProductViewModel>();
}
