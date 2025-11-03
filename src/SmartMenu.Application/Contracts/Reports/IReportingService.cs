using System;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Reports;

namespace SmartMenu.Application.Contracts.Reports;

public interface IReportingService
{
    Task<ReportSnapshot> GenerateDashboardSnapshotAsync(DateTimeOffset asOf, CancellationToken cancellationToken = default);
}
