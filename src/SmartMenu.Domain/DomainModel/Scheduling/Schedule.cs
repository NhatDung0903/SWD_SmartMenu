using SmartMenu.Domain.DomainModel.Common;
using SmartMenu.Domain.DomainModel.Devices;
using SmartMenu.Domain.DomainModel.Playlists;

namespace SmartMenu.Domain.DomainModel.Scheduling;

public class Schedule : BaseEntity, IAggregateRoot
{
    public Guid PlaylistId { get; private set; }
    public Playlist? Playlist { get; private set; }
    public Guid DeviceId { get; private set; }
    public Device? Device { get; private set; }
    public DateTimeOffset StartTime { get; private set; }
    public DateTimeOffset EndTime { get; private set; }
    public string RecurrenceRule { get; private set; } = string.Empty;
    public SchedulePriority Priority { get; private set; } = SchedulePriority.Normal;

    public Schedule(Guid playlistId, Guid deviceId, DateTimeOffset startTime, DateTimeOffset endTime, string recurrenceRule, SchedulePriority priority)
    {
        PlaylistId = playlistId;
        DeviceId = deviceId;
        StartTime = startTime;
        EndTime = endTime;
        RecurrenceRule = recurrenceRule;
        Priority = priority;
    }

    public void Update(DateTimeOffset startTime, DateTimeOffset endTime, string recurrenceRule, SchedulePriority priority)
    {
        StartTime = startTime;
        EndTime = endTime;
        RecurrenceRule = recurrenceRule;
        Priority = priority;
        MarkUpdated();
    }
}

public enum SchedulePriority
{
    Low = 0,
    Normal = 1,
    High = 2
}
