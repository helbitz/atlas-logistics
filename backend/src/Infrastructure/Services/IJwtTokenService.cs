namespace Atlas.Infrastructure.Services;

public interface IJwtTokenService
{
    /// <summary>Access-token lifetime issued by <see cref="GenerateToken"/>.</summary>
    TimeSpan AccessTokenLifetime { get; }

    /// <summary>Refresh-token lifetime the auth endpoints should persist.</summary>
    TimeSpan RefreshTokenLifetime { get; }

    string GenerateToken(Atlas.Domain.Entities.Identity.ApplicationUser user, IList<string> roles);
    string GenerateRefreshToken();
}
