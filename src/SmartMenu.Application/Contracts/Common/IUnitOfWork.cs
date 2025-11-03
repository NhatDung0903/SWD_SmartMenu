using System.Threading;
using System.Threading.Tasks;

namespace SmartMenu.Application.Contracts.Common;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
