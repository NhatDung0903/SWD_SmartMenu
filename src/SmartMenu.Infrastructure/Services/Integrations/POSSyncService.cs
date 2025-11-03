using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Application.Contracts.Integrations;

namespace SmartMenu.Infrastructure.Services.Integrations;

public class POSSyncService : IPOSSyncService
{
    public Task IngestPriceUpdateAsync(string payloadJson, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
