using Atlas.Domain.Entities.Common;
using Atlas.Domain.Enums;
using Atlas.Domain.Entities.Maintenance;

namespace Atlas.Domain.Entities.Fleet;

public class Vehicle : SoftDeleteEntity
{
    public string LicensePlate { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public VehicleType Type { get; set; }
    public VehicleStatus Status { get; set; } = VehicleStatus.Active;
    
    // Capacity
    public decimal MaxWeightKg { get; set; }
    public decimal VolumeCubicMeters { get; set; }
    
    // Fuel
    public string FuelType { get; set; } = "Diesel";
    public decimal TankCapacityLiters { get; set; }
    public decimal AverageConsumptionPer100km { get; set; }
    
    // Tracking
    public string? GpsDeviceId { get; set; }
    public double? CurrentLatitude { get; set; }
    public double? CurrentLongitude { get; set; }
    public DateTime? LastPositionUpdate { get; set; }
    
    // Metadata
    public string? Notes { get; set; }
    public string? PhotoUrl { get; set; }
    public long OrganizationId { get; set; }
    
    // Navigation
    public ICollection<VehicleTelemetry> TelemetryRecords { get; set; } = new List<VehicleTelemetry>();
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
