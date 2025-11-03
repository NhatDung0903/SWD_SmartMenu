using System;
using System.Collections.Generic;
using System.Linq;
using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Orders;

public sealed class MenuOrder : BaseEntity, IAggregateRoot
{
    private readonly List<MenuOrderItem> _items = new();

    public Guid PlaylistId { get; private set; }
    public string PlaylistName { get; private set; }
    public string CustomerName { get; private set; }
    public string CustomerEmail { get; private set; }
    public string CustomerPhone { get; private set; }
    public string Notes { get; private set; }
    public decimal TotalAmount { get; private set; }

    public IReadOnlyCollection<MenuOrderItem> Items => _items.AsReadOnly();

    private MenuOrder() { }

    public MenuOrder(
        Guid playlistId,
        string playlistName,
        string customerName,
        string customerEmail,
        string customerPhone,
        string notes)
    {
        PlaylistId = playlistId;
        PlaylistName = playlistName;
        CustomerName = customerName;
        CustomerEmail = customerEmail;
        CustomerPhone = customerPhone;
        Notes = notes;
    }

    public void AddItem(Guid productId, string sku, string productName, decimal unitPrice, int quantity)
    {
        var item = new MenuOrderItem(Id, productId, sku, productName, unitPrice, quantity);
        _items.Add(item);
        RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        TotalAmount = _items.Sum(i => i.LineTotal);
        MarkUpdated();
    }
}
