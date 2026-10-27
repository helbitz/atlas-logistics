using Atlas.Domain.Exceptions;

namespace Atlas.Application.Interfaces;

/// <summary>
/// The authenticated caller, as derived from the JWT — never from the request body.
/// Every query and command must scope its data access by <see cref="OrganizationId"/>;
/// this is the single seam that makes the multi-tenant model enforceable.
///
/// Kept free of ASP.NET types so the Application layer stays framework-agnostic;
/// the HttpContext-backed implementation lives in Infrastructure.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>Organization id from the "OrganizationId" claim, or null when the caller has none.</summary>
    long? OrganizationId { get; }

    /// <summary>User id from the name-identifier claim.</summary>
    long? UserId { get; }

    bool IsAuthenticated { get; }

    IReadOnlyCollection<string> Roles { get; }

    bool IsInRole(string role);
}

public static class CurrentUserServiceExtensions
{
    /// <summary>
    /// The caller's organization, or a <see cref="DomainException"/> mapped to 401 by the
    /// exception handler. Accounts with no organization (e.g. freshly self-registered users)
    /// must be assigned one before they can read or write tenant data.
    /// </summary>
    public static long RequireOrganizationId(this ICurrentUserService currentUser)
    {
        var orgId = currentUser.OrganizationId;
        if (orgId is null or <= 0)
            throw new DomainException("NO_ORGANIZATION",
                "The authenticated account is not linked to an organization.");

        return orgId.Value;
    }

    /// <summary>
    /// The authenticated user id. Used by endpoints that act on the caller's own record
    /// (profile, password) where an organization claim is irrelevant but an identity is not.
    /// </summary>
    public static long RequireUserId(this ICurrentUserService currentUser)
    {
        var userId = currentUser.UserId;
        if (userId is null or <= 0)
            throw new DomainException("NO_USER",
                "The request is not associated with an authenticated user.");

        return userId.Value;
    }
}
