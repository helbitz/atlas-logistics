using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Atlas.Domain.Entities.Common;
using Atlas.Domain.Entities.Identity;
using Atlas.Domain.Entities.Fleet;
using Atlas.Domain.Entities.Dispatch;
using Atlas.Domain.Entities.Maintenance;
using Atlas.Domain.Entities.Warehouse;
using Atlas.Domain.Entities.Customer;
using Atlas.Application.Interfaces;

namespace Atlas.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<
    ApplicationUser, ApplicationRole, long,
    IdentityUserClaim<long>, ApplicationUserRole, IdentityUserLogin<long>,
    IdentityRoleClaim<long>, IdentityUserToken<long>>, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // Fleet
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleTelemetry> VehicleTelemetry => Set<VehicleTelemetry>();
    public DbSet<DriverProfile> Drivers => Set<DriverProfile>();
    public DbSet<VehicleAssignment> VehicleAssignments => Set<VehicleAssignment>();

    // Dispatch
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<DeliveryStop> DeliveryStops => Set<DeliveryStop>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<Geofence> Geofences => Set<Geofence>();
    public DbSet<GeofenceEvent> GeofenceEvents => Set<GeofenceEvent>();

    // Maintenance
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<Inspection> Inspections => Set<Inspection>();

    // Warehouse
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
    public DbSet<DockSchedule> DockSchedules => Set<DockSchedule>();

    // Customer
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerAddress> CustomerAddresses => Set<CustomerAddress>();

    // Identity extras (Users/Roles/UserRoles already inherited from IdentityDbContext)
    public DbSet<ApplicationOrganization> Organizations => Set<ApplicationOrganization>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Soft-delete filters per entity type (parent + child pairs to avoid query-filter mismatch warnings)
        builder.Entity<Vehicle>().HasQueryFilter(v => !v.IsDeleted);
        builder.Entity<VehicleTelemetry>().HasQueryFilter(t => !t.Vehicle!.IsDeleted);
        builder.Entity<DriverProfile>().HasQueryFilter(d => !d.IsDeleted);
        builder.Entity<VehicleAssignment>().HasQueryFilter(va => !va.Driver!.IsDeleted && !va.Vehicle!.IsDeleted);
        builder.Entity<Delivery>().HasQueryFilter(d => !d.IsDeleted);
        builder.Entity<DeliveryStop>().HasQueryFilter(ds => !ds.Delivery!.IsDeleted);
        builder.Entity<Route>().HasQueryFilter(r => !r.IsDeleted);
        builder.Entity<Geofence>().HasQueryFilter(g => !g.IsDeleted);
        builder.Entity<WorkOrder>().HasQueryFilter(w => !w.IsDeleted);
        builder.Entity<Inspection>().HasQueryFilter(i => !i.IsDeleted);
        builder.Entity<Warehouse>().HasQueryFilter(w => !w.IsDeleted);
        builder.Entity<InventoryItem>().HasQueryFilter(i => !i.IsDeleted);
        builder.Entity<DockSchedule>().HasQueryFilter(d => !d.IsDeleted);
        builder.Entity<Customer>().HasQueryFilter(c => !c.IsDeleted);

        // Fix ApplicationUserRole navigation mapping (avoid shadow FK properties UserId1/RoleId1)
        builder.Entity<ApplicationUserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });
        builder.Entity<ApplicationUserRole>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId);
        builder.Entity<ApplicationUserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);

        // Indexes for performance
        builder.Entity<Vehicle>()
            .HasIndex(v => v.Vin).IsUnique();
        builder.Entity<Vehicle>()
            .HasIndex(v => new { v.OrganizationId, v.LicensePlate });
        builder.Entity<Delivery>()
            .HasIndex(d => d.TrackingNumber).IsUnique();
        builder.Entity<Delivery>()
            .HasIndex(d => d.Status);

        builder.Entity<VehicleTelemetry>()
            .HasIndex(t => new { t.VehicleId, t.CreatedAt });

        // NOTE: The default organization (Id = 1) is seeded by the InitialCreate migration
        // (InsertData), NOT here. Having HasData + a migration insert for the same row causes
        // provider restriction warnings and conflicts. Users/roles are seeded in Program.cs.
    }
}
