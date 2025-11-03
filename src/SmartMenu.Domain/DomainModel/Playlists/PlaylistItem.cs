using SmartMenu.Domain.DomainModel.Common;
using SmartMenu.Domain.DomainModel.Templates;

namespace SmartMenu.Domain.DomainModel.Playlists;

public class PlaylistItem : BaseEntity
{
    public Guid PlaylistId { get; private set; }
    public Playlist? Playlist { get; private set; }
    public Guid TemplateInstanceId { get; private set; }
    public TemplateInstance? TemplateInstance { get; private set; }
    public int DisplayOrder { get; private set; }
    public int DurationSeconds { get; private set; }

    internal PlaylistItem(Guid playlistId, Guid templateInstanceId, int displayOrder, int durationSeconds)
    {
        PlaylistId = playlistId;
        TemplateInstanceId = templateInstanceId;
        DisplayOrder = displayOrder;
        DurationSeconds = durationSeconds;
    }

    public void Reorder(int displayOrder)
    {
        DisplayOrder = displayOrder;
        MarkUpdated();
    }

    public void UpdateDuration(int durationSeconds)
    {
        DurationSeconds = durationSeconds;
        MarkUpdated();
    }
}
