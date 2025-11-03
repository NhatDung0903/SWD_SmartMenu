using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartMenu.Api.Models.Auth;
using SmartMenu.Application.Contracts.Auth;
using SmartMenu.Infrastructure.Persistence;

namespace SmartMenu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private static readonly string[] SelfRegisterRoleNames = { "BrandManager", "StoreStaff" };

    private readonly IAuthService _authService;
    private readonly SmartMenuDbContext _dbContext;

    public AuthController(IAuthService authService, SmartMenuDbContext dbContext)
    {
        _authService = authService;
        _dbContext = dbContext;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> LoginAsync([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var token = await _authService.LoginAsync(request.Email, request.Password, cancellationToken);
        return Ok(new LoginResponse(token));
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (!User.IsInRole("Administrator"))
            {
                return Forbid();
            }

            await _authService.RegisterAsync(request.FullName, request.Email, request.Password, request.RoleId, cancellationToken);
            return CreatedAtAction(nameof(LoginAsync), new { request.Email }, null);
        }

        var role = await _dbContext.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.RoleId, cancellationToken);

        if (role is null)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid role",
                Detail = "The selected role was not found."
            });
        }

        if (!SelfRegisterRoleNames.Contains(role.Name, StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Role not allowed",
                Detail = "This role cannot be self-registered."
            });
        }

        await _authService.RegisterAsync(request.FullName, request.Email, request.Password, role.Id, cancellationToken);
        return CreatedAtAction(nameof(LoginAsync), new { request.Email }, null);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> RefreshAsync([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var token = await _authService.RefreshTokenAsync(request.RefreshToken, cancellationToken);
        return Ok(new LoginResponse(token));
    }
}
