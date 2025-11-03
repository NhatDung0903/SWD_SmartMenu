using System;
using System.Collections.Generic;

namespace SmartMenu.Api.Models.Public;

public sealed record PublicPlaylistDetailResponse(
    Guid Id,
    string Name,
    string Description,
    IReadOnlyList<PublicPlaylistProductResponse> Products);
