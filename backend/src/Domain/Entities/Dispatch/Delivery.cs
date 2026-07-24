using Atlas.Domain.Entities.Common;
using Atlas.Domain.Enums;

namespace Atlas.Domain.Entities.Dispatch;

public class Delivery : SoftDeleteEntity
{
    public string TrackingNumber { get; set; } = string.Empty;
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Pending;
    
    // Schedule
    public DateTime ScheduledPickupDate { get; set; }
    public DateTime? ActualPickupDate { get; set; }
    public DateTime ScheduledDeliveryDate { get; set; }
    public DateTime? ActualDeliveryDate { get; set; }
    
    // Priority & Type
    public int Priority { get; set; } = 0; // 0=normal, 1=urgent, 2=critical
    public string DeliveryType { get; set; } = "Standard";
    
    // Totals
    public decimal TotalWeightKg { get; set; }
    public int TotalPackages { get; set; }
    public decimal DeclaredValue { get; set; }
    
    // Assignment
    public long? AssignedDriverId { get; set; }
    public long? AssignedVehicleId { get; set; }
    public long? RouteId { get; set; }
    
    // Organization & Customer
    public long OrganizationId { get; set; }
    public long CustomerId { get; set; }
    
    // Navigation
    public ICollection<DeliveryStop> Stops { get; set; } = new List<DeliveryStop>();
}
