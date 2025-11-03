using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Application.Contracts.Integrations;

namespace SmartMenu.Infrastructure.Services.Integrations;

public class InventorySyncService : IInventorySyncService
{
    public Task IngestStockUpdateAsync(string payloadJson, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
