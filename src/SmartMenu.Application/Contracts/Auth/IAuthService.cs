using System;
using System.Threading;
using System.Threading.Tasks;

namespace SmartMenu.Application.Contracts.Auth;

public interface IAuthService
{
    Task<string> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
    Task LogoutAsync(CancellationToken cancellationToken = default);
    Task RegisterAsync(string fullName, string email, string password, Guid roleId, CancellationToken cancellationToken = default);
    Task<string> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
}
