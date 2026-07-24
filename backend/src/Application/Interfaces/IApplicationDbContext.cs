using Atlas.Domain.Entities.Fleet;
using Atlas.Domain.Entities.Dispatch;
using Atlas.Domain.Entities.Maintenance;
using Atlas.Domain.Entities.Warehouse;
using Atlas.Domain.Entities.Customer;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Vehicle> Vehicles { get; }
    DbSet<VehicleTelemetry> TelemetryRecords { get; }
    DbSet<DriverProfile> Drivers { get; }
    DbSet<Delivery> Deliveries { get; }
    DbSet<WorkOrder> WorkOrders { get; }
    DbSet<Inspection> Inspections { get; }
    DbSet<Warehouse> Warehouses { get; }
    DbSet<InventoryItem> InventoryItems { get; }
    DbSet<Customer> Customers { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
