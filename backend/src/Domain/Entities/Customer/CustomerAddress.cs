using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Customer;

public class CustomerAddress : BaseEntity
{
    public long CustomerId { get; set; }
    
    public string AddressType { get; set; } = "Delivery"; // Delivery, Billing, Pickup
    public string? Label { get; set; }
    
    public string StreetAddress { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string StateProvince { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = "US";
    
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    
    public bool IsDefault { get; set; }
}
