using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Dispatch;

public class DeliveryStop : BaseEntity
{
    public long DeliveryId { get; set; }
    public int StopSequence { get; set; }
    
    // Address
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string StateProvince { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = "US";
    
    // Coordinates
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    
    // Contact
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    
    // Timing
    public DateTime? ScheduledArrivalTime { get; set; }
    public DateTime? ActualArrivalTime { get; set; }
    public DateTime? ScheduledDepartureTime { get; set; }
    public DateTime? ActualDepartureTime { get; set; }
    
    // Status
    public string StopStatus { get; set; } = "Pending"; // Pending, InProgress, Completed, Failed
    public int PackagesDelivered { get; set; }
    public int PackagesTotal { get; set; }
    public string? ProofOfDeliveryUrl { get; set; }
    public string? DeliveryNotes { get; set; }
    public string? RecipientSignature { get; set; } // base64
    
    // Navigation
    public Delivery? Delivery { get; set; }
}
