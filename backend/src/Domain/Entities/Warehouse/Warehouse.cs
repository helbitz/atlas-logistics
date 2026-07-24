using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Warehouse;

public class Warehouse : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    
    // Address
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string StateProvince { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = "US";
    
    // Coordinates
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    
    // Capacity
    public decimal TotalSquareMeters { get; set; }
    public int DockCount { get; set; }
    public string? ContactPhone { get; set; }
    public string? ManagerName { get; set; }
    
    public bool IsActive { get; set; } = true;
    public long OrganizationId { get; set; }
}
