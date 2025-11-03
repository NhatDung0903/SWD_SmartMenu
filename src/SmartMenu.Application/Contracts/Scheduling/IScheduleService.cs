using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Scheduling;

namespace SmartMenu.Application.Contracts.Scheduling;

public interface IScheduleService
{
    Task<Schedule> CreateScheduleAsync(Guid playlistId, Guid deviceId, DateTimeOffset startTime, DateTimeOffset endTime, string recurrenceRule, SchedulePriority priority, CancellationToken cancellationToken = default);
    Task<Schedule> UpdateScheduleAsync(Guid scheduleId, DateTimeOffset startTime, DateTimeOffset endTime, string recurrenceRule, SchedulePriority priority, CancellationToken cancellationToken = default);
    Task RemoveScheduleAsync(Guid scheduleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Schedule>> GetConflictsAsync(Guid deviceId, DateTimeOffset startTime, DateTimeOffset endTime, CancellationToken cancellationToken = default);
}
