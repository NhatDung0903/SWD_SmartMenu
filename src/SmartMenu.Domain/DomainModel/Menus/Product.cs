using SmartMenu.Domain.DomainModel.Common;

namespace SmartMenu.Domain.DomainModel.Menus;

public class Product : BaseEntity
{
    public string Sku { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal BasePrice { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public bool Availability { get; private set; } = true;
    public Guid CategoryId { get; private set; }
    public Category? Category { get; private set; }
    public string NutritionJson { get; private set; } = "{}";

    public Product(string sku, string name, Guid categoryId)
    {
        Sku = sku;
        Name = name;
        CategoryId = categoryId;
    }

    public void UpdateDetails(string name, string description, decimal price, string imageUrl, string nutritionJson)
    {
        Name = name;
        Description = description;
        BasePrice = price;
        ImageUrl = imageUrl;
        NutritionJson = nutritionJson;
        MarkUpdated();
    }

    public void SetAvailability(bool isAvailable)
    {
        Availability = isAvailable;
        MarkUpdated();
    }
}
