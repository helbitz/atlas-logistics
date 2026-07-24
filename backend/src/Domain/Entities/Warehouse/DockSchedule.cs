using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Warehouse;

public class DockSchedule : SoftDeleteEntity
{
    public long WarehouseId { get; set; }
    public int DockNumber { get; set; }
    
    public DateTime ScheduledArrivalTime { get; set; }
    public DateTime? ActualArrivalTime { get; set; }
    public DateTime ScheduledDepartureTime { get; set; }
    public DateTime? ActualDepartureTime { get; set; }
    
    public long? VehicleId { get; set; }
    public string Status { get; set; } = "Scheduled"; // Scheduled, InProgress, Completed, Cancelled
    
    public string? DriverName { get; set; }
    public string? Notes { get; set; }
}
