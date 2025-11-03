using System;

namespace SmartMenu.Api.Models.Templates;

public sealed record TemplateInstanceResponse(
    Guid Id,
    Guid TemplateId,
    string Name,
    string DataJson,
    string Version,
    string State,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
