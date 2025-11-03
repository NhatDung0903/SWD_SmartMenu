using System;
using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Orders;

public sealed class MenuOrderItem : BaseEntity
{
    public Guid MenuOrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public string Sku { get; private set; }
    public string ProductName { get; private set; }
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal { get; private set; }

    private MenuOrderItem() { }

    internal MenuOrderItem(Guid menuOrderId, Guid productId, string sku, string productName, decimal unitPrice, int quantity)
    {
        MenuOrderId = menuOrderId;
        ProductId = productId;
        Sku = sku;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
        LineTotal = unitPrice * quantity;
    }
}
