using System;

namespace SmartMenu.Api.Models.Menus;

public sealed record ProductResponse(
    Guid Id,
    string Sku,
    string Name,
    string Description,
    decimal Price,
    string ImageUrl,
    string NutritionJson,
    Guid CategoryId,
    string CategoryName,
    bool Availability);
