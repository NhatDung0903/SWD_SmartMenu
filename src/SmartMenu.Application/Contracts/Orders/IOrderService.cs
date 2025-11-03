using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Orders;

namespace SmartMenu.Application.Contracts.Orders;

public interface IOrderService
{
    Task<MenuOrder> CreateAsync(
        Guid playlistId,
        string customerName,
        string customerEmail,
        string customerPhone,
        string notes,
        IReadOnlyCollection<(Guid ProductId, int Quantity)> items,
        CancellationToken cancellationToken = default);
}
