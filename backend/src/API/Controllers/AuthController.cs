using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Atlas.Domain.Entities.Identity;
using Atlas.Domain.Exceptions;
using Atlas.Infrastructure.Services;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        IJwtTokenService tokenService,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _configuration = configuration;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        // Lockout is enforced here (CheckPasswordAsync alone bypasses Identity's counters),
        // so brute force is bounded by AccessFailedCount/LockoutEnd.
        if (user is not null && await _userManager.IsLockedOutAsync(user))
            return StatusCode(StatusCodes.Status429TooManyRequests,
                new { success = false, error = new { code = "ACCOUNT_LOCKED", message = "Too many failed attempts. Try again later." } });

        var passwordValid = user is not null && await _userManager.CheckPasswordAsync(user, request.Password);

        if (user is null || !passwordValid)
        {
            if (user is not null)
                await _userManager.AccessFailedAsync(user);

            // Identical response for unknown email and wrong password.
            return Unauthorized(new { success = false, error = new { code = "INVALID_CREDENTIALS", message = "Invalid email or password." } });
        }

        if (!user.IsActive)
            return StatusCode(StatusCodes.Status403Forbidden,
                new { success = false, error = new { code = "ACCOUNT_DISABLED", message = "This account has been deactivated." } });

        await _userManager.ResetAccessFailedCountAsync(user);
        user.LastLoginAt = DateTime.UtcNow;

        var refreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.Add(_tokenService.RefreshTokenLifetime);
        await _userManager.UpdateAsync(user);

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new
        {
            success = true,
            data = BuildAuthData(user, roles, refreshToken)
        });
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return Unauthorized(new { success = false, error = new { code = "INVALID_REFRESH_TOKEN", message = "Invalid or expired refresh token." } });

        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);

        if (user is null || user.RefreshTokenExpiry is null || user.RefreshTokenExpiry < DateTime.UtcNow || !user.IsActive)
            return Unauthorized(new { success = false, error = new { code = "INVALID_REFRESH_TOKEN", message = "Invalid or expired refresh token." } });

        var roles = await _userManager.GetRolesAsync(user);

        // Rotate the refresh token.
        var newRefreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.Add(_tokenService.RefreshTokenLifetime);
        await _userManager.UpdateAsync(user);

        return Ok(new
        {
            success = true,
            data = BuildAuthData(user, roles, newRefreshToken)
        });
    }

    /// <summary>
    /// Revokes the supplied refresh token. Authenticated by the token itself — not by a
    /// (possibly expired) access token — so sign-out still works after the JWT expires.
    /// </summary>
    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout([FromBody] RefreshRequest request)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);

        if (user is not null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _userManager.UpdateAsync(user);
        }

        // Always 200: the caller's intent (the token is no longer usable) is satisfied either way.
        return Ok(new { success = true });
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        // Multi-org onboarding does not exist yet: new self-service accounts land in the
        // default organization with a non-privileged role. Both are configuration, not magic.
        var defaultOrgRaw = _configuration["Tenancy:DefaultOrganizationId"];
        if (!long.TryParse(defaultOrgRaw, out var defaultOrgId) || defaultOrgId <= 0)
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { success = false, error = new { code = "SIGNUP_UNAVAILABLE", message = "Self-service registration is not configured on this deployment." } });

        var defaultRole = _configuration["Tenancy:DefaultRegistrationRole"] ?? "Customer";

        var user = new ApplicationUser
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserName = request.Email,
            OrganizationId = defaultOrgId,
            EmailConfirmed = false,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            // Identity's own messages ("Email ... is already taken") enumerate accounts.
            await Task.CompletedTask;
            return BadRequest(new
            {
                success = false,
                error = new { code = "REGISTRATION_FAILED", message = "Registration could not be completed with the supplied details." }
            });
        }

        await _userManager.AddToRoleAsync(user, defaultRole);

        return StatusCode(StatusCodes.Status201Created, new { success = true, userId = Convert.ToInt64(user.Id) });
    }

    private object BuildAuthData(ApplicationUser user, IList<string> roles, string refreshToken) => new
    {
        token = _tokenService.GenerateToken(user, roles),
        refreshToken,
        userId = Convert.ToInt64(user.Id),
        userName = user.FullName,
        role = string.Join(",", roles),
        organizationId = user.OrganizationId,
        expiresAt = DateTime.UtcNow.Add(_tokenService.AccessTokenLifetime)
    };
}

public record LoginRequest(string Email, string Password);
public record RegisterRequest(string FirstName, string LastName, string Email, string Password);
public record RefreshRequest(string RefreshToken);
