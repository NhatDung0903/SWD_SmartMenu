using System;
using System.Collections.Generic;

namespace SmartMenu.AdminPortal.ViewModels;

public sealed class TemplatePreviewViewModel
{
    public Guid TemplateId { get; set; }
    public Guid InstanceId { get; set; }
    public string LayoutJson { get; set; } = string.Empty;
    public string DataJson { get; set; } = string.Empty;
    public IList<TemplatePreviewProductViewModel> Products { get; set; } = new List<TemplatePreviewProductViewModel>();
}

public sealed class TemplatePreviewProductViewModel
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public bool Availability { get; set; }
}
