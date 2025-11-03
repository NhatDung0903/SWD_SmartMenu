using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Application.Contracts.Logging;
using SmartMenu.Domain.DomainModel.Logging;

namespace SmartMenu.Infrastructure.Services.Logging;

public class AuditLogService : IAuditLogService
{
    public Task RecordAsync(Guid actorId, string action, string entityType, Guid? entityId, string severity, string detailsJson, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<IReadOnlyList<AuditLog>> QueryAsync(DateTimeOffset? from, DateTimeOffset? to, string? actorEmail, string? severity, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
