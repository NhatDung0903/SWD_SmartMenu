using System.Threading;
using System.Threading.Tasks;

namespace SmartMenu.Application.Contracts.Integrations;

public interface IInventorySyncService
{
    Task IngestStockUpdateAsync(string payloadJson, CancellationToken cancellationToken = default);
}
