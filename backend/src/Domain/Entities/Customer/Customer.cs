using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Customer;

public class Customer : SoftDeleteEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    
    // Billing Address
    public string StreetAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string StateProvince { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = "US";
    
    // Account
    public string? TaxId { get; set; }
    public decimal CreditLimit { get; set; }
    public string PaymentTerms { get; set; } = "Net30";
    public bool IsActive { get; set; } = true;
    
    public long OrganizationId { get; set; }
}
