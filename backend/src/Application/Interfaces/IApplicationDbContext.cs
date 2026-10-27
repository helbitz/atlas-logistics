using Atlas.Domain.Entities.Fleet;
using Atlas.Domain.Entities.Dispatch;
using Atlas.Domain.Entities.Maintenance;
using Atlas.Domain.Entities.Warehouse;
using Atlas.Domain.Entities.Customer;
using Atlas.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Vehicle> Vehicles { get; }
    DbSet<VehicleTelemetry> VehicleTelemetry { get; }
    DbSet<DriverProfile> Drivers { get; }
    DbSet<Delivery> Deliveries { get; }
    DbSet<WorkOrder> WorkOrders { get; }
    DbSet<Inspection> Inspections { get; }
    DbSet<Warehouse> Warehouses { get; }
    DbSet<InventoryItem> InventoryItems { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<ApplicationOrganization> Organizations { get; }
    DbSet<Customer> Customers { get; }
    DbSet<CustomerAddress> CustomerAddresses { get; }
    DbSet<DeliveryStop> DeliveryStops { get; }
    DbSet<ApplicationUser> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
