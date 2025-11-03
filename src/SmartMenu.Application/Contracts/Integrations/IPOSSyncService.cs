using System.Threading;
using System.Threading.Tasks;

namespace SmartMenu.Application.Contracts.Integrations;

public interface IPOSSyncService
{
    Task IngestPriceUpdateAsync(string payloadJson, CancellationToken cancellationToken = default);
}
