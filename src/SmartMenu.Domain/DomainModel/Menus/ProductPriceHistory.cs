using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Menus;

public class ProductPriceHistory : BaseEntity, IAggregateRoot
{
    public Guid ProductId { get; private set; }
    public Product? Product { get; private set; }
    public decimal OldPrice { get; private set; }
    public decimal NewPrice { get; private set; }
    public Guid ChangedByUserId { get; private set; }

    public ProductPriceHistory(Guid productId, decimal oldPrice, decimal newPrice, Guid changedByUserId)
    {
        ProductId = productId;
        OldPrice = oldPrice;
        NewPrice = newPrice;
        ChangedByUserId = changedByUserId;
    }
}
