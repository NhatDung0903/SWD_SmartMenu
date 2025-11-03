using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMenu.Application.Contracts.Auth;
using SmartMenu.Domain.DomainModel.Auth;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Infrastructure.Services.Auth;

public sealed class AuthService : IAuthService
{
    private readonly SmartMenuDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        SmartMenuDbContext dbContext,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        ILogger<AuthService> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _logger = logger;
    }

    public async Task<string> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Email and password are required.");
        }

        var user = await _dbContext.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        if (user is null || !user.IsActive || !_passwordHasher.Verify(password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for {Email}.", email);
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        user.SetLastLogin(DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return _tokenGenerator.GenerateToken(user);
    }

    public Task LogoutAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    public async Task RegisterAsync(string fullName, string email, string password, Guid roleId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Full name, email, and password are required.");
        }

        var exists = await _dbContext.Users.AnyAsync(u => u.Email == email, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("A user with the provided email already exists.");
        }

        var role = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken);
        if (role is null)
        {
            throw new InvalidOperationException("Role not found.");
        }

        var user = new User(fullName, email, roleId);
        user.SetPasswordHash(_passwordHasher.Hash(password));
        user.Activate();

        await _dbContext.Users.AddAsync(user, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {Email} registered with role {Role}.", email, role.Name);
    }

    public async Task<string> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw new ArgumentException("Refresh token cannot be empty.", nameof(refreshToken));
        }

        var principal = _tokenGenerator.ValidateToken(refreshToken, validateLifetime: false);
        if (principal is null)
        {
            throw new UnauthorizedAccessException("Invalid refresh token.");
        }

        var userIdValue = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdValue, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid refresh token.");
        }

        var user = await _dbContext.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException("User no longer active.");
        }

        return _tokenGenerator.GenerateToken(user);
    }
}
