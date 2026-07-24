using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Dispatch;

public class GeofenceEvent : BaseEntity
{
    public long GeofenceId { get; set; }
    public long VehicleId { get; set; }
    public string EventType { get; set; } = "Enter"; // Enter, Exit, Dwell
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
