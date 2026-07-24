namespace Atlas.Infrastructure.Services;

public interface IJwtTokenService
{
    string GenerateToken(Atlas.Domain.Entities.Identity.ApplicationUser user, IList<string> roles);
    string GenerateRefreshToken();
}
