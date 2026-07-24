using Atlas.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Atlas.Domain.Entities.Identity;

public class ApplicationRole : IdentityRole<long>
{
    public UserRole RoleType { get; set; } = UserRole.Dispatcher;
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; } = false;
    
    public ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();
}
