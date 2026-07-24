using Atlas.Domain.Entities.Common;
using Atlas.Domain.Enums;

namespace Atlas.Domain.Entities.Maintenance;

public class WorkOrder : SoftDeleteEntity
{
    public string WorkOrderNumber { get; set; } = string.Empty;
    public long VehicleId { get; set; }
    public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Scheduled;
    
    // Type & Description
    public string MaintenanceType { get; set; } = string.Empty; // Oil Change, Tire Rotation, Brake Inspection, etc.
    public string Description { get; set; } = string.Empty;
    public int Priority { get; set; } = 0; // 0=Low, 1=Medium, 2=High, 3=Urgent
    
    // Scheduling
    public DateTime ScheduledDate { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    
    // Cost & Parts
    public decimal EstimatedCost { get; set; }
    public decimal ActualCost { get; set; }
    public string? VendorName { get; set; }
    public string? VendorContact { get; set; }
    
    // Results
    public string? TechnicianNotes { get; set; }
    public decimal OdometerAtServiceKm { get; set; }
    
    public long OrganizationId { get; set; }
}
