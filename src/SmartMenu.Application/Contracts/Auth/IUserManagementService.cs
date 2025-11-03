using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Auth;

namespace SmartMenu.Application.Contracts.Auth;

public interface IUserManagementService
{
    Task<User> CreateUserAsync(string fullName, string email, string password, Guid roleId, CancellationToken cancellationToken = default);
    Task<User> UpdateUserAsync(Guid userId, string fullName, string email, Guid roleId, CancellationToken cancellationToken = default);
    Task DeactivateUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Role>> ListRolesAsync(CancellationToken cancellationToken = default);
}
