using System.ComponentModel.DataAnnotations;

namespace SmartMenu.Api.Models.Playlists;

public sealed class PlaylistStatusRequest
{
    [Required]
    [RegularExpression("Draft|Ready|Published|Archived", ErrorMessage = "Invalid status.")]
    public string Status { get; set; } = "Draft";
}
