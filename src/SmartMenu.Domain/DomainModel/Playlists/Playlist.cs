using System.Collections.Generic;
using SmartMenu.Domain.DomainModel.Auth;
using SmartMenu.Domain.DomainModel.Common;
using SmartMenu.Domain.DomainModel.Templates;

namespace SmartMenu.Domain.DomainModel.Playlists;

public class Playlist : BaseEntity, IAggregateRoot
{
    private readonly List<PlaylistItem> _items = new();

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public Guid CreatedByUserId { get; private set; }
    public User? CreatedBy { get; private set; }
    public PlaylistStatus LifecycleStatus { get; private set; } = PlaylistStatus.Draft;
    public IReadOnlyCollection<PlaylistItem> Items => _items.AsReadOnly();

    public Playlist(string name, string description, Guid createdByUserId)
    {
        Name = name;
        Description = description;
        CreatedByUserId = createdByUserId;
    }

    public void Update(string name, string description)
    {
        Name = name;
        Description = description;
        MarkUpdated();
    }

    public void ChangeStatus(PlaylistStatus status)
    {
        LifecycleStatus = status;
        MarkUpdated();
    }

    public void AddItem(Guid templateInstanceId, int order, int durationSeconds)
    {
        var item = new PlaylistItem(Id, templateInstanceId, order, durationSeconds);
        _items.Add(item);
        MarkUpdated();
    }

    public void ClearItems()
    {
        _items.Clear();
        MarkUpdated();
    }
}

public enum PlaylistStatus
{
    Draft = 0,
    Ready = 1,
    Published = 2,
    Archived = 3
}
