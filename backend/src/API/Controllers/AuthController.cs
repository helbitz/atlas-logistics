using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Atlas.Domain.Entities.Identity;
using Atlas.Infrastructure.Services;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _tokenService;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        IJwtTokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        
        if (user == null)
            return BadRequest(new { success = false, error = new { code = "INVALID_CREDENTIALS", message = "Invalid email or password." } });

        // Verify password using UserManager's built-in hasher
        var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
        
        if (!passwordValid)
            return BadRequest(new { success = false, error = new { code = "INVALID_CREDENTIALS", message = "Invalid email or password." } });

        var roles = await _userManager.GetRolesAsync(user);
        
        var refreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return Ok(new 
        { 
            success = true, 
            data = new 
            { 
                token = _tokenService.GenerateToken(user, roles),
                refreshToken = refreshToken,
                userId = Convert.ToInt64(user.Id),
                userName = user.FullName,
                role = string.Join(",", roles),
                expiresAt = DateTime.UtcNow.AddHours(8)
            } 
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);

        if (user == null || user.RefreshTokenExpiry == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            return Unauthorized(new { success = false, error = new { code = "INVALID_REFRESH_TOKEN", message = "Invalid or expired refresh token." } });

        var roles = await _userManager.GetRolesAsync(user);

        // Rotate the refresh token
        var newRefreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return Ok(new
        {
            success = true,
            data = new
            {
                token = _tokenService.GenerateToken(user, roles),
                refreshToken = newRefreshToken,
                userId = Convert.ToInt64(user.Id),
                userName = user.FullName,
                role = string.Join(",", roles),
                expiresAt = DateTime.UtcNow.AddHours(8)
            }
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] RefreshRequest request)
    {
        // Clear the refresh token so it can no longer be used to obtain access tokens.
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);
        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _userManager.UpdateAsync(user);
        }

        return Ok(new { success = true });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            UserName = request.Email,
            OrganizationId = 1
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(new { success = false, error = new { code = "REGISTRATION_FAILED", message = string.Join(", ", result.Errors.Select(e => e.Description)) } });

        // Assign default role (Customer)
        await _userManager.AddToRoleAsync(user, "Customer");

        return Ok(new { success = true, userId = Convert.ToInt64(user.Id) });
    }
}

public record LoginRequest(string Email, string Password);
public record RegisterRequest(string FirstName, string LastName, string Email, string Password);
public record RefreshRequest(string RefreshToken);
