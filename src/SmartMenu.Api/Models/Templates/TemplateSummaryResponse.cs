using System;

namespace SmartMenu.Api.Models.Templates;

public sealed record TemplateSummaryResponse(
    Guid Id,
    string Name,
    string Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
