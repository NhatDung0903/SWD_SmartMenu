using System;

namespace SmartMenu.Api.Models.Public;

public sealed record PublicPlaylistProductResponse(
    Guid ProductId,
    string Sku,
    string Name,
    decimal Price,
    string Description,
    string ImageUrl,
    bool Availability);
