using System;

namespace SmartMenu.Api.Models.Menus;

public sealed record PriceHistoryResponse(Guid Id, decimal OldPrice, decimal NewPrice, Guid ChangedByUserId, DateTimeOffset CreatedAt);
