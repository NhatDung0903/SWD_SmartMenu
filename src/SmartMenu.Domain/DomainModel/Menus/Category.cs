using System.Collections.Generic;
using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Menus;

public class Category : BaseEntity, IAggregateRoot
{
    private readonly List<Product> _products = new();

    public string Name { get; private set; } = string.Empty;
    public IReadOnlyCollection<Product> Products => _products.AsReadOnly();

    public Category(string name)
    {
        Name = name;
    }

    public void Rename(string name)
    {
        Name = name;
        MarkUpdated();
    }

    internal void AddProduct(Product product)
    {
        _products.Add(product);
    }
}
