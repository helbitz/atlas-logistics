namespace Atlas.Application.Features.Users;

/// <summary>
/// The caller's own profile. Email is deliberately absent from update payloads: changing a
/// login identity needs a verification flow, not a form field.
/// </summary>
public record UserProfileDto(
    long Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string? PhoneNumber,
    string? ProfilePictureUrl,
    string? PreferredLanguage,
    string? TimeZone,
    long? OrganizationId,
    IReadOnlyList<string> Roles,
    bool IsActive);
