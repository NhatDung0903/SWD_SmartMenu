using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMenu.Application.Contracts.Orders;
using SmartMenu.Domain.DomainModel.Orders;
using SmartMenu.Domain.DomainModel.Playlists;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Infrastructure.Services.Orders;

public sealed class OrderService : IOrderService
{
    private readonly SmartMenuDbContext _dbContext;
    private readonly ILogger<OrderService> _logger;

    public OrderService(SmartMenuDbContext dbContext, ILogger<OrderService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<MenuOrder> CreateAsync(
        Guid playlistId,
        string customerName,
        string customerEmail,
        string customerPhone,
        string notes,
        IReadOnlyCollection<(Guid ProductId, int Quantity)> items,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new ArgumentException("Vui lòng nhập họ tên khách hàng.", nameof(customerName));
        }

        var normalizedItems = items?
            .Where(i => i.Quantity > 0)
            .GroupBy(i => i.ProductId)
            .Select(g => (ProductId: g.Key, Quantity: g.Sum(x => x.Quantity)))
            .ToList() ?? new List<(Guid ProductId, int Quantity)>();

        if (!normalizedItems.Any())
        {
            throw new InvalidOperationException("Đơn hàng cần ít nhất một sản phẩm.");
        }

        var playlist = await _dbContext.Playlists
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == playlistId, cancellationToken)
            ?? throw new InvalidOperationException("Không tìm thấy danh sách phát.");

        if (playlist.LifecycleStatus != PlaylistStatus.Published)
        {
            throw new InvalidOperationException("Danh sách phát chưa sẵn sàng để đặt món.");
        }

        var productIds = normalizedItems.Select(i => i.ProductId).ToList();
        var products = await _dbContext.Products
            .Where(p => productIds.Contains(p.Id))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (products.Count != productIds.Count)
        {
            throw new InvalidOperationException("Một hoặc nhiều sản phẩm đã chọn không tồn tại.");
        }

        foreach (var product in products)
        {
            if (!product.Availability)
            {
                throw new InvalidOperationException($"Sản phẩm {product.Name} tạm ngừng phục vụ.");
            }
        }

        var order = new MenuOrder(
            playlist.Id,
            playlist.Name,
            customerName,
            customerEmail ?? string.Empty,
            customerPhone ?? string.Empty,
            notes ?? string.Empty);

        foreach (var item in normalizedItems)
        {
            var product = products.First(p => p.Id == item.ProductId);
            order.AddItem(product.Id, product.Sku, product.Name, product.BasePrice, item.Quantity);
        }

        await _dbContext.MenuOrders.AddAsync(order, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Order {OrderId} created for playlist {PlaylistId}", order.Id, playlist.Id);
        return order;
    }
}
