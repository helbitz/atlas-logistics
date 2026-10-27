using Atlas.Domain.Entities.Common;
using Atlas.Domain.Enums;
using Atlas.Domain.Entities.Identity;

namespace Atlas.Domain.Entities.Fleet;

public class DriverProfile : SoftDeleteEntity
{
    public long? UserId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public DriverStatus Status { get; set; } = DriverStatus.Available;
    
    // License
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseClass { get; set; } = string.Empty;
    public DateTime LicenseIssuedDate { get; set; }
    public DateTime LicenseExpiryDate { get; set; }
    
    // Personal. A driver is usually a person on the road without a login, so the profile
    // carries their own contact details: `UserId` links an account *optionally*, and until
    // these columns existed CreateDriverCommand demanded a name and email, validated them and
    // then threw them away — the driver list could not say who any row was.
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string FullName => $"{FirstName} {LastName}".Trim();

    public DateTime DateOfBirth { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    
    // Performance metrics
    public decimal SafetyScore { get; set; } = 100m;
    public int TotalDeliveriesCompleted { get; set; }
    public int TotalViolations { get; set; }
    
    public string? PhotoUrl { get; set; }
    public long OrganizationId { get; set; }
    
    // Navigation
    public ApplicationUser? User { get; set; }
}
