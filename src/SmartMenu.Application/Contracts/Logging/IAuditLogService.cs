using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Logging;

namespace SmartMenu.Application.Contracts.Logging;

public interface IAuditLogService
{
    Task RecordAsync(Guid actorId, string action, string entityType, Guid? entityId, string severity, string detailsJson, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AuditLog>> QueryAsync(DateTimeOffset? from, DateTimeOffset? to, string? actorEmail, string? severity, CancellationToken cancellationToken = default);
}
