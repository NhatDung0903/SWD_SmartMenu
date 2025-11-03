using System.ComponentModel.DataAnnotations;

namespace SmartMenu.Api.Models.Playlists;

public sealed class PlaylistRequest
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;
}
