using System;
using System.Collections.Generic;

namespace SmartMenu.Application.Contracts.Templates;

public sealed record TemplatePreviewModel(
    Guid TemplateId,
    Guid InstanceId,
    string LayoutJson,
    string DataJson,
    IReadOnlyCollection<TemplatePreviewProduct> Products);

public sealed record TemplatePreviewProduct(
    Guid ProductId,
    string Sku,
    string Name,
    decimal Price,
    string Description,
    string ImageUrl,
    bool Availability);
