using System;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class PriceHistoryViewModel
{
    public Guid Id { get; set; }
    public decimal OldPrice { get; set; }
    public decimal NewPrice { get; set; }
    public Guid ChangedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
