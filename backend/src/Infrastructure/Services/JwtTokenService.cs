using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Atlas.Infrastructure.Services;

public class JwtTokenService : IJwtTokenService
{
    public const string OrganizationIdClaim = "OrganizationId";

    private readonly byte[] _key;
    private readonly string _issuer;
    private readonly string _audience;

    public TimeSpan AccessTokenLifetime { get; }
    public TimeSpan RefreshTokenLifetime { get; }

    public JwtTokenService(IConfiguration config)
    {
        var key = config["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
            throw new InvalidOperationException(
                "Jwt:Key must be configured with at least 32 bytes (HMAC-SHA256 signing key).");

        _key = Encoding.UTF8.GetBytes(key);
        _issuer = config["Jwt:Issuer"] ?? "https://api.atlas.local";
        _audience = config["Jwt:Audience"] ?? "https://app.atlas.local";

        // Short-lived access tokens; the refresh token carries the session.
        AccessTokenLifetime = TimeSpan.FromMinutes(ReadPositiveInt(config["Jwt:AccessTokenMinutes"], 30));
        RefreshTokenLifetime = TimeSpan.FromDays(ReadPositiveInt(config["Jwt:RefreshTokenDays"], 7));
    }

    public string GenerateToken(Atlas.Domain.Entities.Identity.ApplicationUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            // Name / Email are optional columns; Claim forbids null values.
            new(ClaimTypes.Name, string.IsNullOrWhiteSpace(user.FullName) ? user.Email ?? user.UserName ?? user.Id.ToString() : user.FullName),
        };

        if (!string.IsNullOrWhiteSpace(user.Email))
            claims.Add(new Claim(ClaimTypes.Email, user.Email));

        // Only emit the tenant claim when the account actually has one — an empty claim
        // silently grants "organization 0" semantics downstream.
        if (user.OrganizationId is > 0)
            claims.Add(new Claim(OrganizationIdClaim, user.OrganizationId.Value.ToString()));

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.Add(AccessTokenLifetime),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(_key), SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// 256 bits from the OS CSPRNG. Refresh tokens are bearer credentials: GUIDv4 has
    /// ~122 bits and shares one generator across the process.
    /// </summary>
    public string GenerateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static int ReadPositiveInt(string? raw, int fallback) =>
        int.TryParse(raw, out var value) && value > 0 ? value : fallback;
}
