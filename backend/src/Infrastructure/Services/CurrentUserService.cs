using System.Security.Claims;
using Atlas.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Atlas.Infrastructure.Services;

/// <summary>
/// Reads the caller's identity from the authenticated HttpContext principal.
/// The claims are produced by <see cref="JwtTokenService"/> and validated by the JWT
/// handler, so they cannot be forged by the request body.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    public const string OrganizationIdClaim = "OrganizationId";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public long? OrganizationId =>
        long.TryParse(Principal?.FindFirst(OrganizationIdClaim)?.Value, out var value) ? value : null;

    public long? UserId =>
        long.TryParse(Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var value) ? value : null;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public IReadOnlyCollection<string> Roles =>
        Principal is null
            ? Array.Empty<string>()
            : Principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();

    public bool IsInRole(string role) => Principal?.IsInRole(role) == true;
}
