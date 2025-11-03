using System;

namespace SmartMenu.Api.Models.Playlists;

public sealed record PlaylistSummaryResponse(
    Guid Id,
    string Name,
    string Status,
    Guid CreatedByUserId,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
