using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartMenu.Api.Models.Playlists;

public sealed class PlaylistItemsRequest
{
    [Required]
    public IList<PlaylistItemInput> Items { get; set; } = new List<PlaylistItemInput>();
}

public sealed class PlaylistItemInput
{
    [Required]
    public Guid TemplateInstanceId { get; set; }

    [Range(1, int.MaxValue)]
    public int Order { get; set; }

    [Range(1, int.MaxValue)]
    public int DurationSeconds { get; set; }
}
