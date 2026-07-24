using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Dispatch;

public class Geofence : SoftDeleteEntity
{
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public decimal RadiusMeters { get; set; }
    public string Type { get; set; } = "Circle"; // Circle, Polygon
    public string? PolygonCoordinates { get; set; } // GeoJSON polygon
    
    public bool IsActive { get; set; } = true;
    public long OrganizationId { get; set; }
}
