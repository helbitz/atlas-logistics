using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Maintenance;

public class Inspection : SoftDeleteEntity
{
    public string InspectionNumber { get; set; } = string.Empty;
    public long VehicleId { get; set; }
    public long DriverId { get; set; }
    
    // Type: Pre-trip, Post-trip, Annual, DOT
    public string InspectionType { get; set; } = "PreTrip";
    public bool Passed { get; set; }
    public DateTime InspectionDate { get; set; }
    
    // Results stored as JSON for flexible checklists
    public string? ChecklistResults { get; set; }
    public string? DefectsFound { get; set; }
    public string? PhotosJson { get; set; } // Array of photo URLs
    
    public long OrganizationId { get; set; }
}
