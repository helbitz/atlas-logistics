using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Customer;
using Atlas.Domain.Entities.Dispatch;
using Atlas.Domain.Entities.Fleet;
using Atlas.Domain.Entities.Identity;
using Atlas.Domain.Entities.Maintenance;
using Atlas.Domain.Entities.Warehouse;

namespace Atlas.Application.Tests;

/// <summary>
/// Minimal in-memory DbContext implementing IApplicationDbContext for unit tests.
/// EF Core InMemory handles Add / SaveChangesAsync / LINQ so handlers can be exercised
/// without a real database.
/// </summary>
public class TestDbContext : DbContext, IApplicationDbContext
{
    public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleTelemetry> VehicleTelemetry => Set<VehicleTelemetry>();
    public DbSet<DriverProfile> Drivers => Set<DriverProfile>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<Inspection> Inspections => Set<Inspection>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ApplicationOrganization> Organizations => Set<ApplicationOrganization>();
    public DbSet<CustomerAddress> CustomerAddresses => Set<CustomerAddress>();
    public DbSet<DeliveryStop> DeliveryStops => Set<DeliveryStop>();
    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Fix ApplicationUserRole composite key (required by InMemory provider)
        builder.Entity<ApplicationUserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });
    }
}