using System;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Application.Contracts.Reports;
using SmartMenu.Domain.DomainModel.Reports;

namespace SmartMenu.Infrastructure.Services.Reports;

public class ReportingService : IReportingService
{
    public Task<ReportSnapshot> GenerateDashboardSnapshotAsync(DateTimeOffset asOf, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
