using System.Security.Claims;
using SmartMenu.Domain.DomainModel.Auth;

namespace SmartMenu.Application.Contracts.Auth;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
    ClaimsPrincipal? ValidateToken(string token, bool validateLifetime = true);
}
