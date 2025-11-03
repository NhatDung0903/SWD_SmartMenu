using System;
using System.Collections.Generic;

namespace SmartMenu.Api.Models.Playlists;

public sealed record PlaylistDetailResponse(
    Guid Id,
    string Name,
    string Description,
    string Status,
    Guid CreatedByUserId,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyCollection<PlaylistItemResponse> Items);

public sealed record PlaylistItemResponse(
    Guid Id,
    Guid TemplateInstanceId,
    int Order,
    int DurationSeconds);
