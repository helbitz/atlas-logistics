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
    private readonly ICurrentUserService? _currentUser;

    /// <param name="currentUser">
    /// Used only to stamp who created/changed a row. Optional so the design-time factory
    /// and tests can construct the context without a request.
    /// </param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
        ICurrentUserService? currentUser = null) : base(options)
    {
        _currentUser = currentUser;
    }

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

        ConfigureTenantIndexes(builder);
        ConfigureConcurrencyTokens(builder);

        builder.Entity<VehicleTelemetry>()
            .HasIndex(t => new { t.VehicleId, t.CreatedAt });

        builder.Entity<DeliveryStop>()
            .HasIndex(s => new { s.DeliveryId, s.StopSequence })
            .IsUnique();

        builder.Entity<AuditLog>()
            .HasIndex(a => new { a.UserId, a.CreatedAt });
        builder.Entity<AuditLog>()
            .HasIndex(a => new { a.EntityType, a.EntityId });

        builder.Entity<ApplicationUser>()
            .HasIndex(u => u.OrganizationId);

        // NOTE: The default organization (Id = 1), the roles and the first operator are
        // seeded by idempotent code in Program.cs, not by a migration: that keeps seeding
        // provider-neutral and re-runnable.
    }

    /// <summary>
    /// Every tenant-owned table is filtered by OrganizationId at query time, which only
    /// scales when the column is indexed, and every handler-side uniqueness check needs a
    /// database constraint behind it — application checks alone race.
    ///
    /// Uniqueness is *per organization* and excludes soft-deleted rows, so archiving a
    /// vehicle never blocks re-registering the same plate later.
    /// </summary>
    private static void ConfigureTenantIndexes(ModelBuilder builder)
    {
        const string notDeleted = "\"IsDeleted\" = FALSE";

        builder.Entity<Vehicle>().HasIndex(v => v.OrganizationId);
        builder.Entity<Vehicle>()
            .HasIndex(v => new { v.OrganizationId, v.LicensePlate })
            .IsUnique().HasFilter(notDeleted);
        // A VIN is manufactured unique; two tenants must never claim the same one.
        builder.Entity<Vehicle>()
            .HasIndex(v => v.Vin)
            .IsUnique().HasFilter(notDeleted);

        builder.Entity<DriverProfile>().HasIndex(d => d.OrganizationId);
        builder.Entity<DriverProfile>()
            .HasIndex(d => new { d.OrganizationId, d.LicenseNumber })
            .IsUnique().HasFilter(notDeleted);
        builder.Entity<DriverProfile>()
            .HasIndex(d => new { d.OrganizationId, d.EmployeeNumber })
            .IsUnique().HasFilter(notDeleted);

        builder.Entity<Customer>().HasIndex(c => c.OrganizationId);
        builder.Entity<Customer>()
            .HasIndex(c => new { c.OrganizationId, c.Email })
            .IsUnique().HasFilter(notDeleted);

        builder.Entity<Warehouse>().HasIndex(w => w.OrganizationId);
        builder.Entity<Warehouse>()
            .HasIndex(w => new { w.OrganizationId, w.Code })
            .IsUnique().HasFilter(notDeleted);

        builder.Entity<Delivery>().HasIndex(d => d.OrganizationId);
        builder.Entity<Delivery>()
            .HasIndex(d => new { d.OrganizationId, d.TrackingNumber })
            .IsUnique().HasFilter(notDeleted);
        // The dispatch board filters by status and orders by date.
        builder.Entity<Delivery>()
            .HasIndex(d => new { d.OrganizationId, d.Status, d.ScheduledDeliveryDate });

        builder.Entity<WorkOrder>().HasIndex(w => w.OrganizationId);
        builder.Entity<WorkOrder>()
            .HasIndex(w => new { w.OrganizationId, w.WorkOrderNumber })
            .IsUnique().HasFilter(notDeleted);
        builder.Entity<WorkOrder>()
            .HasIndex(w => new { w.OrganizationId, w.Status });

        builder.Entity<Inspection>().HasIndex(i => i.OrganizationId);
        builder.Entity<Route>().HasIndex(r => r.OrganizationId);
        builder.Entity<Geofence>().HasIndex(g => g.OrganizationId);
        // DockSchedule has no OrganizationId column — it is reached through its warehouse.
        builder.Entity<DockSchedule>().HasIndex(d => new { d.WarehouseId, d.ScheduledArrivalTime });
        builder.Entity<InventoryItem>().HasIndex(i => i.WarehouseId);
    }

    /// <summary>
    /// PostgreSQL's system <c>xmin</c> column used as an optimistic-concurrency token: no
    /// extra column, no trigger. Two dispatchers editing the same delivery can no longer
    /// silently overwrite each other — the loser gets a concurrency conflict (HTTP 409).
    ///
    /// <c>Vehicle</c> is deliberately excluded: telemetry ingest writes the same row on
    /// every GPS ping, so a conflict there would turn a routine concurrent position update
    /// into a 409.
    /// </summary>
    private static void ConfigureConcurrencyTokens(ModelBuilder builder)
    {
        foreach (var entityType in new[]
                 {
                     typeof(Delivery), typeof(WorkOrder),
                     typeof(DriverProfile), typeof(Customer), typeof(Warehouse),
                 })
        {
            builder.Entity(entityType)
                .Property<uint>("xmin")
                .IsRowVersion();
        }
    }

    /// <summary>
    /// CreatedAt/UpdatedAt/DeletedAt and the acting user were previously set (or not set)
    /// by each handler, so most rows had null audit columns. Stamping happens here once.
    /// </summary>
    private void ApplyAuditInformation()
    {
        var now = DateTime.UtcNow;
        var actor = _currentUser?.UserId?.ToString() ?? "system";

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.CreatedAt == default)
                        entry.Entity.CreatedAt = now;
                    if (string.IsNullOrWhiteSpace(entry.Entity.CreatedBy))
                        entry.Entity.CreatedBy = actor;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    if (string.IsNullOrWhiteSpace(entry.Entity.UpdatedBy))
                        entry.Entity.UpdatedBy = actor;

                    if (entry.Entity is SoftDeleteEntity soft && soft.IsDeleted && soft.DeletedAt is null)
                        soft.DeletedAt = now;
                    break;
            }
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditInformation();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}
