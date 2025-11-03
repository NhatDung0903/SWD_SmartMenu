using System;

namespace SmartMenu.Api.Models.Templates;

public sealed record TemplateDetailResponse(
    Guid Id,
    string Name,
    string LayoutJson,
    string MetadataJson,
    string Status,
    Guid CreatedByUserId,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
