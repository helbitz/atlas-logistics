using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Atlas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Vehicles
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `Vehicles` " +
                "(`Id`, `LicensePlate`, `Vin`, `Make`, `Model`, `Year`, `Type`, `Status`, " +
                "`MaxWeightKg`, `VolumeCubicMeters`, `FuelType`, `TankCapacityLiters`, `AverageConsumptionPer100km`, " +
                "`GpsDeviceId`, `CurrentLatitude`, `CurrentLongitude`, `LastPositionUpdate`, " +
                "`Notes`, `PhotoUrl`, `OrganizationId`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, 'TRK-001', '1HGBH41JXMN109186', 'Volvo', 'FH16', 2023, 0, 0, 20000, 35.5, 'Diesel', 400, 38.5, 'GPS-001', 47.6062, -122.3321, '2025-01-15 10:00:00', 'Heavy-duty tractor', 'https://example.com/photos/volvo-fh16.jpg', 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, 'VAN-002', '2FTRX20G5XCA12345', 'Ford', 'Transit', 2022, 1, 0, 1500, 12.0, 'Diesel', 100, 9.5, 'GPS-002', 47.6101, -122.3315, '2025-01-15 10:05:00', 'Cargo van', 'https://example.com/photos/ford-transit.jpg', 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(3, 'TRK-003', '3HGDG43JXMN123456', 'Kenworth', 'W900', 2021, 0, 0, 22000, 40.0, 'Diesel', 450, 42.0, 'GPS-003', 47.6082, -122.3456, '2025-01-15 09:55:00', 'Long-haul truck', 'https://example.com/photos/kenworth-w900.jpg', 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(4, 'REF-004', '1HRDT43JXMN654321', 'Freightliner', 'Cascadia', 2024, 0, 2, 20000, 38.0, 'Diesel', 420, 40.0, 'GPS-004', 47.5952, -122.3384, '2025-01-15 08:30:00', 'Refrigerated truck', 'https://example.com/photos/cascadia-ref.jpg', 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(5, 'VAN-005', 'WAUZZZ4JZ9DU12345', 'Mercedes-Benz', 'Sprinter', 2023, 1, 0, 1200, 8.5, 'Diesel', 75, 7.8, 'GPS-005', 47.6128, -122.3451, '2025-01-15 09:20:00', 'Delivery van', 'https://example.com/photos/sprinter.jpg', 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Vehicle Telemetry
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `VehicleTelemetry` " +
                "(`Id`, `VehicleId`, `Latitude`, `Longitude`, `SpeedKmh`, `Heading`, `FuelLevelPercent`, `IsEngineOn`, `IsIdle`, `OdometerKm`, `EngineTemperatureCelsius`, `IgnitionStatus`, `CreatedAt`) " +
                "VALUES " +
                "(1, 1, 47.6062, -122.3321, 55.5, 180, 85.0, 1, 0, 125000.5, 88, 'Running', '2025-01-15 10:00:00'), " +
                "(2, 2, 47.6101, -122.3315, 32.0, 90, 72.0, 1, 1, 48500.0, 91, 'Idling', '2025-01-15 10:05:00'), " +
                "(3, 3, 47.6082, -122.3456, 68.0, 270, 92.0, 1, 0, 210000.8, 85, 'Running', '2025-01-15 09:55:00'), " +
                "(4, 4, 47.5952, -122.3384, 0.0, 0, 100.0, 0, 0, 15000.0, 20, 'Off', '2025-01-15 08:30:00'), " +
                "(5, 5, 47.6128, -122.3451, 45.0, 45, 60.0, 1, 0, 8200.5, 89, 'Running', '2025-01-15 09:20:00');"
            );

            // Customers
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `Customers` " +
                "(`Id`, `CompanyName`, `ContactPerson`, `Email`, `Phone`, `StreetAddress`, `City`, `StateProvince`, `PostalCode`, `Country`, `TaxId`, `CreditLimit`, `PaymentTerms`, `IsActive`, `OrganizationId`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, 'Metro Distributors', 'Sarah Johnson', 'sarah@metrodist.com', '555-0101', '1200 Industrial Blvd', 'Seattle', 'WA', '98101', 'US', '12-3456789', 50000.0, 'Net30', 1, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, 'Portside Logistics', 'Mike Chen', 'mike@portside.com', '555-0102', '500 Harbor Drive', 'Tacoma', 'WA', '98401', 'US', '23-4567890', 75000.0, 'Net30', 1, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(3, 'Summit Retail Co', 'Emily Davis', 'emily@summitretail.com', '555-0103', '2500 Mountain View Rd', 'Spokane', 'WA', '99201', 'US', '34-5678901', 25000.0, 'Net15', 1, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(4, 'Pacific Trade Group', 'David Wilson', 'david@ptg.com', '555-0104', '800 Market Street', 'Portland', 'OR', '97201', 'US', '45-6789012', 100000.0, 'Net30', 1, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(5, 'Cascade Manufacturing', 'Lisa Brown', 'lisa@cascademfg.com', '555-0105', '3200 Industrial Way', 'Seattle', 'WA', '98103', 'US', '56-7890123', 30000.0, 'Net30', 1, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Customer Addresses
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `CustomerAddresses` " +
                "(`Id`, `CustomerId`, `AddressType`, `Label`, `StreetAddress`, `AddressLine2`, `City`, `StateProvince`, `PostalCode`, `Country`, `Latitude`, `Longitude`, `IsDefault`) " +
                "VALUES " +
                "(1, 1, 'Delivery', 'Main Warehouse', '1200 Industrial Blvd', NULL, 'Seattle', 'WA', '98101', 'US', 47.6062, -122.3321, 1), " +
                "(2, 2, 'Delivery', 'Port Facility', '500 Harbor Drive', NULL, 'Tacoma', 'WA', '98401', 'US', 47.2529, -122.4443, 1), " +
                "(3, 3, 'Delivery', 'Distribution Center', '2500 Mountain View Rd', NULL, 'Spokane', 'WA', '99201', 'US', 47.6062, -117.4031, 1), " +
                "(4, 4, 'Delivery', 'Retail Outlet', '800 Market Street', '#200', 'Portland', 'OR', '97201', 'US', 45.5152, -122.6784, 1), " +
                "(5, 5, 'Delivery', 'Factory Floor', '3200 Industrial Way', NULL, 'Seattle', 'WA', '98103', 'US', 47.6145, -122.3211, 1);"
            );

            // Warehouses
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `Warehouses` " +
                "(`Id`, `Name`, `Code`, `StreetAddress`, `City`, `StateProvince`, `PostalCode`, `Country`, `Latitude`, `Longitude`, `TotalSquareMeters`, `DockCount`, `ContactPhone`, `ManagerName`, `IsActive`, `OrganizationId`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, 'Atlus Distribution Center', 'DC-01', '1000 Logistics Way', 'Seattle', 'WA', '98101', 'US', 47.6062, -122.3321, 50000.0, 12, '555-0201', 'Robert Garcia', 1, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, 'Regional Fulfillment Hub', 'RF-02', '2500 Distribution Ave', 'Tacoma', 'WA', '98401', 'US', 47.2529, -122.4443, 30000.0, 8, '555-0202', 'Maria Lopez', 1, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(3, 'Urban Consolidation Point', 'UC-03', '750 Downtown Plaza', 'Portland', 'OR', '97201', 'US', 45.5152, -122.6784, 15000.0, 4, '555-0203', 'James Miller', 1, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Inventory Items
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `InventoryItems` " +
                "(`Id`, `Sku`, `Name`, `Description`, `Category`, `LengthCm`, `WidthCm`, `HeightCm`, `WeightKg`, `QuantityOnHand`, `ReorderLevel`, `UnitOfMeasure`, `WarehouseId`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, 'PKG-001', 'Cardboard Box 12x12x12', 'Standard moving box', 'Packaging', 30, 30, 30, 0.5, 500, 100, 'Each', 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, 'PKG-002', 'Bubble Wrap Sheet', '100cm x 100cm protective wrap', 'Packaging', 100, 100, 1, 0.2, 200, 50, 'Each', 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(3, 'PKG-003', 'Pallet 48x40', 'Standard wooden shipping pallet', 'Packaging', 121.9, 101.6, 14, 25.0, 100, 25, 'Each', 2, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(4, 'PKG-004', 'Strapping Tape 3M', 'Industrial adhesive tape', 'Packaging', 5, 5, 5, 0.3, 75, 20, 'Each', 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(5, 'PKG-005', 'Foam Padding Roll', 'Protective foam padding', 'Packaging', 100, 10, 10, 2.0, 30, 10, 'Each', 3, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Dock Schedules
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `DockSchedules` " +
                "(`Id`, `WarehouseId`, `DockNumber`, `ScheduledArrivalTime`, `ActualArrivalTime`, `ScheduledDepartureTime`, `ActualDepartureTime`, `VehicleId`, `Status`, `DriverName`, `Notes`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, 1, 1, '2025-01-15 10:00:00', NULL, '2025-01-15 12:00:00', NULL, 1, 'Scheduled', 'James Smith', 'Loading Zone A', '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, 1, 2, '2025-01-15 11:00:00', NULL, '2025-01-15 13:00:00', NULL, 2, 'Scheduled', 'Maria Garcia', 'Loading Zone B', '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(3, 2, 1, '2025-01-15 14:00:00', NULL, '2025-01-15 16:00:00', NULL, 3, 'Scheduled', 'David Kim', 'Dock 1', '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Routes
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `Routes` " +
                "(`Id`, `Name`, `Description`, `PlannedStartDate`, `ActualStartDate`, `EstimatedEndDate`, `ActualEndDate`, `TotalDistanceKm`, `StopCount`, `Status`, `IsOptimized`, `OptimizationAlgorithm`, `OrganizationId`, `AssignedDriverId`, `AssignedVehicleId`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, 'Seattle-Downtown Loop', 'Morning delivery circuit', '2025-01-15 08:00:00', NULL, '2025-01-15 12:00:00', NULL, 45.5, 5, 'Planned', 0, NULL, 1, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, 'I-5 North Corridor', 'Long-haul to Portland', '2025-01-16 06:00:00', NULL, '2025-01-16 14:00:00', NULL, 230.0, 3, 'Planned', 1, 'TSP-Optimizer', 1, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(3, 'Regional Distribution', 'Warehouse to customer cluster', '2025-01-15 09:00:00', NULL, '2025-01-15 17:00:00', NULL, 120.0, 8, 'Planned', 0, NULL, 1, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Deliveries
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `Deliveries` " +
                "(`Id`, `TrackingNumber`, `Status`, `ScheduledPickupDate`, `ActualPickupDate`, `ScheduledDeliveryDate`, `ActualDeliveryDate`, `Priority`, `DeliveryType`, `TotalWeightKg`, `TotalPackages`, `DeclaredValue`, `AssignedDriverId`, `AssignedVehicleId`, `RouteId`, `OrganizationId`, `CustomerId`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, 'DEL-2025-0001', 0, '2025-01-15 08:00:00', NULL, '2025-01-15 14:00:00', NULL, 0, 'Standard', 500.0, 12, 2500.0, NULL, 1, 1, 1, 1, '2025-01-15 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, 'DEL-2025-0002', 1, '2025-01-15 09:00:00', NULL, '2025-01-15 15:00:00', NULL, 1, 'Express', 1200.0, 24, 5000.0, NULL, 2, 1, 1, 2, '2025-01-15 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(3, 'DEL-2025-0003', 0, '2025-01-16 06:00:00', NULL, '2025-01-16 14:00:00', NULL, 2, 'Standard', 800.0, 6, 1800.0, NULL, 3, 2, 1, 3, '2025-01-15 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(4, 'DEL-2025-0004', 0, '2025-01-15 10:00:00', NULL, '2025-01-15 16:00:00', NULL, 0, 'Standard', 350.0, 8, 1200.0, NULL, 5, 1, 1, 4, '2025-01-15 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(5, 'DEL-2025-0005', 2, '2025-01-15 11:00:00', NULL, '2025-01-15 17:00:00', NULL, 1, 'Express', 650.0, 10, 3000.0, NULL, 2, 1, 1, 5, '2025-01-15 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Delivery Stops
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `DeliveryStops` " +
                "(`Id`, `DeliveryId`, `StopSequence`, `AddressLine1`, `AddressLine2`, `City`, `StateProvince`, `PostalCode`, `Country`, `Latitude`, `Longitude`, `ContactName`, `ContactPhone`, `ScheduledArrivalTime`, `ActualArrivalTime`, `ScheduledDepartureTime`, `ActualDepartureTime`, `StopStatus`, `PackagesDelivered`, `PackagesTotal`, `ProofOfDeliveryUrl`, `DeliveryNotes`, `RecipientSignature`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`) " +
                "VALUES " +
                "(1, 1, 1, '1200 Industrial Blvd', NULL, 'Seattle', 'WA', '98101', 'US', 47.6062, -122.3321, 'Sarah Johnson', '555-0101', '2025-01-15 08:30:00', NULL, '2025-01-15 09:00:00', NULL, 'Pending', 0, 12, NULL, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL), " +
                "(2, 1, 2, '1200 Industrial Blvd', NULL, 'Seattle', 'WA', '98101', 'US', 47.6062, -122.3321, 'Sarah Johnson', '555-0101', '2025-01-15 13:00:00', NULL, '2025-01-15 13:30:00', NULL, 'Pending', 0, 12, NULL, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL), " +
                "(3, 2, 1, '2500 Distribution Ave', NULL, 'Tacoma', 'WA', '98401', 'US', 47.2529, -122.4443, 'Mike Chen', '555-0102', '2025-01-15 09:30:00', NULL, '2025-01-15 10:00:00', NULL, 'Pending', 0, 24, NULL, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL), " +
                "(4, 2, 2, '500 Harbor Drive', NULL, 'Tacoma', 'WA', '98401', 'US', 47.2529, -122.4443, 'Mike Chen', '555-0102', '2025-01-15 14:00:00', NULL, '2025-01-15 14:30:00', NULL, 'Pending', 0, 24, NULL, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL), " +
                "(5, 3, 1, '750 Downtown Plaza', NULL, 'Portland', 'OR', '97201', 'US', 45.5152, -122.6784, 'Emily Davis', '555-0103', '2025-01-16 07:00:00', NULL, '2025-01-16 07:30:00', NULL, 'Pending', 0, 6, NULL, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL), " +
                "(6, 4, 1, '3200 Industrial Way', NULL, 'Seattle', 'WA', '98103', 'US', 47.6145, -122.3211, 'Lisa Brown', '555-0105', '2025-01-15 10:30:00', NULL, '2025-01-15 11:00:00', NULL, 'Pending', 0, 8, NULL, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL), " +
                "(7, 4, 2, '3200 Industrial Way', NULL, 'Seattle', 'WA', '98103', 'US', 47.6145, -122.3211, 'Lisa Brown', '555-0105', '2025-01-15 15:00:00', NULL, '2025-01-15 15:30:00', NULL, 'Pending', 0, 8, NULL, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL), " +
                "(8, 5, 1, '800 Market Street', '#200', 'Portland', 'OR', '97201', 'US', 45.5152, -122.6784, 'David Wilson', '555-0104', '2025-01-15 11:30:00', NULL, '2025-01-15 12:00:00', NULL, 'Pending', 0, 10, NULL, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL), " +
                "(9, 5, 2, '800 Market Street', '#200', 'Portland', 'OR', '97201', 'US', 45.5152, -122.6784, 'David Wilson', '555-0104', '2025-01-15 16:00:00', NULL, '2025-01-15 16:30:00', NULL, 'Pending', 0, 10, NULL, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL), " +
                "(10, 5, 3, '800 Market Street', '#200', 'Portland', 'OR', '97201', 'US', 45.5152, -122.6784, 'David Wilson', '555-0104', '2025-01-15 17:30:00', NULL, '2025-01-15 18:00:00', NULL, 'Pending', 0, 10, NULL, NULL, NULL, '2025-01-15 00:00:00', NULL, NULL, NULL);"
            );

            // Geofences
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `Geofences` " +
                "(`Id`, `Name`, `OrganizationId`, `Latitude`, `Longitude`, `RadiusMeters`, `Type`, `PolygonCoordinates`, `IsActive`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, 'Seattle Warehouse Zone', 1, 47.6062, -122.3321, 500, 'Circle', NULL, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, 'Port of Seattle', 1, 47.5800, -122.3400, 800, 'Circle', NULL, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Geofence Events
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `GeofenceEvents` " +
                "(`Id`, `GeofenceId`, `VehicleId`, `EventType`, `Latitude`, `Longitude`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`) " +
                "VALUES " +
                "(1, 1, 1, 'Entry', 47.6062, -122.3321, '2025-01-15 08:00:00', NULL, NULL, NULL), " +
                "(2, 2, 1, 'Exit', 47.6060, -122.3320, '2025-01-15 08:30:00', NULL, NULL, NULL), " +
                "(3, 1, 2, 'Entry', 47.6058, -122.3318, '2025-01-15 09:05:00', NULL, NULL, NULL);"
            );

            // Work Orders
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `WorkOrders` " +
                "(`Id`, `WorkOrderNumber`, `VehicleId`, `Status`, `MaintenanceType`, `Description`, `Priority`, `ScheduledDate`, `StartedAt`, `CompletedAt`, `EstimatedCost`, `ActualCost`, `VendorName`, `VendorContact`, `TechnicianNotes`, `OdometerAtServiceKm`, `OrganizationId`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, 'WO-2025-001', 1, 0, 'Oil Change', 'Replace engine oil and filter', 1, '2025-01-10 08:00:00', NULL, NULL, 350.0, 320.0, 'Seattle Auto Shop', '555-0301', 'Oil was dark, filter replaced', 125000.5, 1, '2025-01-05 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, 'WO-2025-002', 2, 1, 'Tire Rotation', 'Rotate tires and check alignment', 0, '2025-01-12 09:00:00', '2025-01-12 09:30:00', NULL, 120.0, NULL, 'Quick Lube', '555-0302', NULL, 48500.0, 1, '2025-01-08 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(3, 'WO-2025-003', 4, 2, 'Inspection', 'Scheduled maintenance inspection', 2, '2025-01-14 10:00:00', '2025-01-14 11:30:00', '2025-01-14 14:00:00', 250.0, 280.0, 'Freightliner Service', '555-0303', 'All systems nominal, minor wear noted', 15000.0, 1, '2025-01-09 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Inspections
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `Inspections` " +
                "(`Id`, `VehicleId`, `OrganizationId`, `InspectionNumber`, `InspectionType`, `Passed`, `InspectionDate`, `ChecklistResults`, `DefectsFound`, `PhotosJson`, `DriverId`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, 1, 1, 'INSP-001', 'PreTrip', 1, '2025-01-10 08:00:00', 'Brake test: PASS, Lights: PASS, Tires: PASS', 'No defects found', NULL, 1, '2025-01-10 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, 2, 1, 'INSP-002', 'PostTrip', 1, '2025-01-12 09:20:00', 'Engine check: PASS, Fluid levels: OK', 'Tires show uneven wear on outer edges', NULL, 2, '2025-01-12 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(3, 3, 1, 'INSP-003', 'Annual', 1, '2025-01-13 14:00:00', 'Complete safety inspection: All systems nominal', 'Minor rust spot on rear bumper', NULL, 3, '2025-01-13 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Driver Profiles (UserId NULL - users created at runtime in Program.cs)
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `Drivers` " +
                "(`Id`, `UserId`, `EmployeeNumber`, `Status`, `LicenseNumber`, `LicenseClass`, `LicenseIssuedDate`, `LicenseExpiryDate`, `DateOfBirth`, `EmergencyContactName`, `EmergencyContactPhone`, `SafetyScore`, `TotalDeliveriesCompleted`, `TotalViolations`, `PhotoUrl`, `OrganizationId`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`, `IsDeleted`, `DeletedAt`) " +
                "VALUES " +
                "(1, NULL, 'DRV-001', 0, 'LIC-10001', 'Class A', '2020-05-15', '2030-05-15', '1985-03-22', 'Jane Smith', '555-0901', 98.5, 150, 2, NULL, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(2, NULL, 'DRV-002', 0, 'LIC-10002', 'Class A', '2019-11-10', '2029-11-10', '1990-07-14', 'Bob Garcia', '555-0902', 95.0, 180, 1, NULL, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(3, NULL, 'DRV-003', 0, 'LIC-10003', 'Class B', '2021-03-20', '2031-03-20', '1988-11-30', 'Carol Lee', '555-0903', 92.3, 95, 0, NULL, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(4, NULL, 'DRV-004', 0, 'LIC-10004', 'Class A', '2018-07-01', '2028-07-01', '1982-01-15', 'Mike Chen', '555-0904', 99.1, 220, 0, NULL, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL), " +
                "(5, NULL, 'DRV-005', 0, 'LIC-10005', 'Class C', '2022-01-15', '2032-01-15', '1995-09-25', 'Anna Park', '555-0905', 88.0, 75, 3, NULL, 1, '2025-01-01 00:00:00', NULL, NULL, NULL, 0, NULL);"
            );

            // Vehicle Assignments
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `VehicleAssignments` " +
                "(`Id`, `DriverId`, `VehicleId`, `AssignedAt`, `EndedAt`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`) " +
                "VALUES " +
                "(1, 1, 1, '2025-01-01 00:00:00', NULL, '2025-01-01 00:00:00', NULL, NULL, NULL), " +
                "(2, 2, 2, '2025-01-01 00:00:00', NULL, '2025-01-01 00:00:00', NULL, NULL, NULL), " +
                "(3, 3, 3, '2025-01-01 00:00:00', NULL, '2025-01-01 00:00:00', NULL, NULL, NULL), " +
                "(4, 4, 4, '2025-01-01 00:00:00', NULL, '2025-01-01 00:00:00', NULL, NULL, NULL), " +
                "(5, 5, 5, '2025-01-01 00:00:00', NULL, '2025-01-01 00:00:00', NULL, NULL, NULL);"
            );

            // Audit Logs
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `AuditLogs` " +
                "(`Id`, `Action`, `CreatedAt`, `CreatedBy`, `EntityId`, `EntityType`, `IpAddress`, `NewValues`, `OldValues`, `UpdatedAt`, `UpdatedBy`, `UserAgent`, `UserId`) " +
                "VALUES " +
                "(1, 'SYSTEM_SEED', '2025-01-01 00:00:00', 'System', 1, 'Organization', NULL, NULL, NULL, NULL, NULL, NULL, NULL), " +
                "(2, 'SYSTEM_SEED', '2025-01-01 00:00:00', 'System', 1, 'Role', NULL, NULL, NULL, NULL, NULL, NULL, NULL), " +
                "(3, 'SYSTEM_SEED', '2025-01-01 00:00:00', 'System', 1, 'User', NULL, NULL, NULL, NULL, NULL, NULL, NULL), " +
                "(4, 'SYSTEM_SEED', '2025-01-01 00:00:00', 'System', 1, 'Vehicle', NULL, NULL, NULL, NULL, NULL, NULL, NULL), " +
                "(5, 'SYSTEM_SEED', '2025-01-01 00:00:00', 'System', 1, 'Customer', NULL, NULL, NULL, NULL, NULL, NULL, NULL), " +
                "(6, 'SYSTEM_SEED', '2025-01-01 00:00:00', 'System', 1, 'Warehouse', NULL, NULL, NULL, NULL, NULL, NULL, NULL), " +
                "(7, 'SYSTEM_SEED', '2025-01-01 00:00:00', 'System', 1, 'Delivery', NULL, NULL, NULL, NULL, NULL, NULL, NULL), " +
                "(8, 'SYSTEM_SEED', '2025-01-01 00:00:00', 'System', 1, 'Route', NULL, NULL, NULL, NULL, NULL, NULL, NULL);"
            );

            // Inventory Transactions
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO `InventoryTransactions` " +
                "(`Id`, `ItemId`, `TransactionType`, `QuantityChange`, `QuantityBefore`, `QuantityAfter`, `ReferenceNumber`, `Notes`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy`) " +
                "VALUES " +
                "(1, 1, 'Inbound', 500, 0, 500, 'TXN-001', 'Initial stocking', '2025-01-01 00:00:00', 'System', NULL, NULL), " +
                "(2, 2, 'Inbound', 200, 0, 200, 'TXN-002', 'Initial stocking', '2025-01-01 00:00:00', 'System', NULL, NULL), " +
                "(3, 3, 'Inbound', 100, 0, 100, 'TXN-003', 'Initial stocking', '2025-01-01 00:00:00', 'System', NULL, NULL), " +
                "(4, 4, 'Inbound', 75, 0, 75, 'TXN-004', 'Initial stocking', '2025-01-01 00:00:00', 'System', NULL, NULL), " +
                "(5, 5, 'Inbound', 30, 0, 30, 'TXN-005', 'Initial stocking', '2025-01-01 00:00:00', 'System', NULL, NULL);"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM `AuditLogs`;");
            migrationBuilder.Sql("DELETE FROM `InventoryTransactions`;");
            migrationBuilder.Sql("DELETE FROM `AspNetUserRoles`;");
            migrationBuilder.Sql("DELETE FROM `AspNetUsers` WHERE `Id` > 1;");
            migrationBuilder.Sql("DELETE FROM `GeofenceEvents`;");
            migrationBuilder.Sql("DELETE FROM `Geofences`;");
            migrationBuilder.Sql("DELETE FROM `WorkOrders`;");
            migrationBuilder.Sql("DELETE FROM `Inspections`;");
            migrationBuilder.Sql("DELETE FROM `VehicleAssignments`;");
            migrationBuilder.Sql("DELETE FROM `DeliveryStops`;");
            migrationBuilder.Sql("DELETE FROM `Deliveries`;");
            migrationBuilder.Sql("DELETE FROM `Routes`;");
            migrationBuilder.Sql("DELETE FROM `DockSchedules`;");
            migrationBuilder.Sql("DELETE FROM `InventoryItems`;");
            migrationBuilder.Sql("DELETE FROM `Warehouses`;");
            migrationBuilder.Sql("DELETE FROM `CustomerAddresses`;");
            migrationBuilder.Sql("DELETE FROM `Customers`;");
            migrationBuilder.Sql("DELETE FROM `VehicleTelemetry`;");
            migrationBuilder.Sql("DELETE FROM `Drivers`;");
            migrationBuilder.Sql("DELETE FROM `Vehicles`;");
        }
    }
}