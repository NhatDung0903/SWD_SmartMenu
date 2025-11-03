using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMenu.Api.Models.Users;
using SmartMenu.Application.Contracts.Auth;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrator")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserManagementService _userManagementService;
    private readonly SmartMenuDbContext _dbContext;

    public UsersController(IUserManagementService userManagementService, SmartMenuDbContext dbContext)
    {
        _userManagementService = userManagementService;
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetUsersAsync(CancellationToken cancellationToken)
    {
        var users = await _dbContext.Users
            .Include(u => u.Role)
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .ToListAsync(cancellationToken);

        var response = users.Select(u => new UserResponse(u.Id, u.FullName, u.Email, u.Role?.Name ?? string.Empty, u.IsActive));
        return Ok(response);
    }

    [HttpGet("roles")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<RoleResponse>>> GetRolesAsync(CancellationToken cancellationToken)
    {
        var roles = await _userManagementService.ListRolesAsync(cancellationToken);
        var response = roles.Select(r => new RoleResponse(r.Id, r.Name));
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<UserResponse>> CreateAsync([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await _userManagementService.CreateUserAsync(request.FullName, request.Email, request.Password, request.RoleId, cancellationToken);
        return CreatedAtAction(nameof(GetUsersAsync), new { id = user.Id }, new UserResponse(user.Id, user.FullName, user.Email, user.Role?.Name ?? string.Empty, user.IsActive));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserResponse>> UpdateAsync(Guid id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await _userManagementService.UpdateUserAsync(id, request.FullName, request.Email, request.RoleId, cancellationToken);
        return Ok(new UserResponse(user.Id, user.FullName, user.Email, user.Role?.Name ?? string.Empty, user.IsActive));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        await _userManagementService.DeactivateUserAsync(id, cancellationToken);
        return NoContent();
    }
}
