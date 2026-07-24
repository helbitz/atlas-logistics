using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Dispatch;

public class Route : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    // Planning
    public DateTime PlannedStartDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? EstimatedEndDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    
    // Metrics
    public decimal TotalDistanceKm { get; set; }
    public int StopCount { get; set; }
    public string Status { get; set; } = "Planned"; // Planned, InProgress, Completed, Cancelled
    
    // Optimization
    public bool IsOptimized { get; set; }
    public string? OptimizationAlgorithm { get; set; }
    
    public long OrganizationId { get; set; }
    public long? AssignedDriverId { get; set; }
    public long? AssignedVehicleId { get; set; }
}
