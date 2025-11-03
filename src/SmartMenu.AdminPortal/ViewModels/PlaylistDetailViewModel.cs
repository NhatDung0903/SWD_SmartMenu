using System;
using System.Collections.Generic;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class PlaylistDetailViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid CreatedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public IList<PlaylistItemViewModel> Items { get; set; } = new List<PlaylistItemViewModel>();
}

public sealed class PlaylistItemViewModel
{
    public Guid Id { get; set; }
    public Guid TemplateInstanceId { get; set; }
    public int Order { get; set; }
    public int DurationSeconds { get; set; }
}
