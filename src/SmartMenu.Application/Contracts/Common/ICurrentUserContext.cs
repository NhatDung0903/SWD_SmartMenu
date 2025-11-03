using System;

namespace SmartMenu.Application.Contracts.Common;

public interface ICurrentUserContext
{
    Guid UserId { get; }
    string Email { get; }
    bool IsInRole(string role);
}
