namespace Atlas.Application.DTOs;

public record DeliveryDto(
    long Id,
    string TrackingNumber,
    string Status,
    DateTime ScheduledPickupDate,
    DateTime? ActualPickupDate,
    DateTime ScheduledDeliveryDate,
    DateTime? ActualDeliveryDate,
    int Priority,
    decimal TotalWeightKg,
    int TotalPackages,
    long? AssignedDriverId,
    long CustomerId,
    string CustomerName
);

public record CreateDeliveryDto(
    DateTime ScheduledPickupDate,
    DateTime ScheduledDeliveryDate,
    int Priority = 0,
    string DeliveryType = "Standard",
    decimal TotalWeightKg = 0,
    int TotalPackages = 0,
    long CustomerId = 0,
    long OrganizationId = 0,
    List<CreateStopDto> Stops = null!
);

public record CreateStopDto(
    string AddressLine1,
    string City,
    string StateProvince,
    string PostalCode,
    double Latitude,
    double Longitude,
    int PackagesCount = 1,
    string? ContactName = null,
    string? ContactPhone = null
);

public record DashboardStatsDto(
    long TotalVehicles,
    long ActiveVehicles,
    long TotalDrivers,
    long AvailableDrivers,
    long PendingDeliveries,
    long InTransitDeliveries,
    long CompletedDeliveriesToday,
    long OverdueMaintenance,
    double AverageDeliveryTimeHours,
    double OnTimeDeliveryRate
);

public record LoginDto(string Email, string Password);
public record RegisterDto(string FirstName, string LastName, string Email, string Password, string OrganizationName);
