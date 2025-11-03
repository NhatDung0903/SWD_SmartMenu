using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Application.Contracts.Scheduling;
using SmartMenu.Domain.DomainModel.Scheduling;

namespace SmartMenu.Infrastructure.Services.Scheduling;

public class ScheduleService : IScheduleService
{
    public Task<Schedule> CreateScheduleAsync(Guid playlistId, Guid deviceId, DateTimeOffset startTime, DateTimeOffset endTime, string recurrenceRule, SchedulePriority priority, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<Schedule> UpdateScheduleAsync(Guid scheduleId, DateTimeOffset startTime, DateTimeOffset endTime, string recurrenceRule, SchedulePriority priority, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task RemoveScheduleAsync(Guid scheduleId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<Schedule>> GetConflictsAsync(Guid deviceId, DateTimeOffset startTime, DateTimeOffset endTime, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
