using System;

namespace SmartMenu.Api.Models.Users;

public sealed record UserResponse(Guid Id, string FullName, string Email, string RoleName, bool IsActive);
