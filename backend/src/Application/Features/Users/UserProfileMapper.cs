using Atlas.Domain.Entities.Identity;

namespace Atlas.Application.Features.Users;

internal static class UserProfileMapper
{
    public static UserProfileDto ToDto(ApplicationUser user) => new(
        user.Id,
        user.FirstName,
        user.LastName,
        user.FullName,
        user.Email ?? string.Empty,
        user.PhoneNumber,
        user.ProfilePictureUrl,
        user.PreferredLanguage,
        user.TimeZone,
        user.OrganizationId,
        user.UserRoles
            .Select(ur => ur.Role?.Name)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name!)
            .Distinct()
            .ToList(),
        // Read-only here: deactivating an account is an administrative action with no
        // endpoint yet, but the UI needs to show the state the login path enforces.
        user.IsActive);
}
