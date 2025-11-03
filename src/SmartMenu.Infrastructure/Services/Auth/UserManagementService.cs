using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SmartMenu.Application.Contracts.Auth;
using SmartMenu.Domain.DomainModel.Auth;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Infrastructure.Services.Auth;

public sealed class UserManagementService : IUserManagementService
{
    private readonly SmartMenuDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<UserManagementService> _logger;

    public UserManagementService(
        SmartMenuDbContext dbContext,
        IPasswordHasher passwordHasher,
        ILogger<UserManagementService> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<User> CreateUserAsync(string fullName, string email, string password, Guid roleId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Full name, email, and password are required.");
        }

        var exists = await _dbContext.Users.AnyAsync(u => u.Email == email, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        var role = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken)
                   ?? throw new InvalidOperationException("Role not found.");

        var user = new User(fullName, email, roleId);
        user.SetPasswordHash(_passwordHasher.Hash(password));
        user.Activate();

        await _dbContext.Users.AddAsync(user, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await _dbContext.Entry(user).Reference(u => u.Role).LoadAsync(cancellationToken);

        _logger.LogInformation("Created user {Email} with role {Role}.", email, role.Name);
        return user;
    }

    public async Task<User> UpdateUserAsync(Guid userId, string fullName, string email, Guid roleId, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
                   ?? throw new InvalidOperationException("User not found.");

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Full name and email are required.");
        }

        var emailConflict = await _dbContext.Users
            .AnyAsync(u => u.Email == email && u.Id != userId, cancellationToken);
        if (emailConflict)
        {
            throw new InvalidOperationException("Another user already uses the provided email.");
        }

        var role = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Id == roleId, cancellationToken)
                   ?? throw new InvalidOperationException("Role not found.");

        user.UpdateProfile(fullName, email);
        user.AssignRole(roleId);

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _dbContext.Entry(user).Reference(u => u.Role).LoadAsync(cancellationToken);

        _logger.LogInformation("Updated user {Email}.", email);
        return user;
    }

    public async Task DeactivateUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
                   ?? throw new InvalidOperationException("User not found.");

        user.Deactivate();
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Deactivated user {Email}.", user.Email);
    }

    public async Task<IReadOnlyList<Role>> ListRolesAsync(CancellationToken cancellationToken = default)
    {
        var roles = await _dbContext.Roles
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);

        return roles;
    }
}
