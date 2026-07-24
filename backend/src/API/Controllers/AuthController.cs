using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
        
        return Ok(new 
        { 
            success = true, 
            data = new 
            { 
                token = _tokenService.GenerateToken(user, roles),
                refreshToken = _tokenService.GenerateRefreshToken(),
                userId = Convert.ToInt64(user.Id),
                userName = user.FullName,
                role = string.Join(",", roles),
                expiresAt = DateTime.UtcNow.AddHours(8)
            } 
        });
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
