using Microsoft.AspNetCore.Identity;
using Atlas.Domain.Entities.Fleet;

namespace Atlas.Domain.Entities.Identity;

public class ApplicationUser : IdentityUser<long>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    
    public string FullName => $"{FirstName} {LastName}".Trim();
    
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public string? PhoneNumberVerified { get; set; }
    public string? PreferredLanguage { get; set; } = "en-US";
    public string? TimeZone { get; set; } = "UTC";
    
    // Refresh token (persisted so it can be validated; cleared on logout / rotation)
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    
    // Navigation properties
    public long? OrganizationId { get; set; }
    public ApplicationOrganization? Organization { get; set; }
    public ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
    public ICollection<DriverProfile> DriverProfiles { get; set; } = new List<DriverProfile>();
}
