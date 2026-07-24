using Atlas.Domain.Entities.Common;
using Atlas.Domain.Enums;

namespace Atlas.Domain.Entities.Identity;

public class ApplicationOrganization : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? LegalName { get; set; }
    public string? TaxId { get; set; }
    public string? Industry { get; set; }
    public string? Website { get; set; }
    public string? LogoUrl { get; set; }
    
    // Address
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string StateProvince { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = "US";
    
    // Subscription
    public SubscriptionPlan CurrentPlan { get; set; } = SubscriptionPlan.Free;
    public DateTime? TrialEndsAt { get; set; }
    public DateTime? SubscriptionStartsAt { get; set; }
    public DateTime? SubscriptionEndsAt { get; set; }
    
    // Limits
    public int MaxVehicles { get; set; } = 10;
    public int MaxUsers { get; set; } = 5;
    public int MaxWarehouses { get; set; } = 2;
    
    public bool IsActive { get; set; } = true;
    public string? StripeCustomerId { get; set; }
    
    // Navigation - use fully qualified name to avoid namespace conflict
    public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    public ICollection<Atlas.Domain.Entities.Warehouse.Warehouse> Warehouses { get; set; } = new List<Atlas.Domain.Entities.Warehouse.Warehouse>();
}
