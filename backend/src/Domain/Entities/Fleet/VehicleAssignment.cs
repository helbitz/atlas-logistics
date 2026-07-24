using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Fleet;

public class VehicleAssignment : BaseEntity
{
    public long DriverId { get; set; }
    public long VehicleId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndedAt { get; set; }
    public bool IsActive => !EndedAt.HasValue;
    
    // Navigation
    public DriverProfile? Driver { get; set; }
    public Vehicle? Vehicle { get; set; }
}
