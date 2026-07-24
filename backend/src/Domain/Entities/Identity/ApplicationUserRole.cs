using Microsoft.AspNetCore.Identity;

namespace Atlas.Domain.Entities.Identity;

public class ApplicationUserRole : IdentityUserRole<long>
{
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public string? AssignedBy { get; set; }
    
    public ApplicationUser? User { get; set; }
    public ApplicationRole? Role { get; set; }
}
