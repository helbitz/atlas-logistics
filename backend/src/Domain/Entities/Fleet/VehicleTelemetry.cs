using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Fleet;

public class VehicleTelemetry : BaseEntity
{
    public long VehicleId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public decimal SpeedKmh { get; set; }
    public int Heading { get; set; } // degrees 0-360
    public decimal FuelLevelPercent { get; set; }
    public bool IsEngineOn { get; set; }
    public bool IsIdle { get; set; }
    public decimal OdometerKm { get; set; }
    public int EngineTemperatureCelsius { get; set; }
    public string? IgnitionStatus { get; set; }
    
    // Navigation
    public Vehicle? Vehicle { get; set; }
}
