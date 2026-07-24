namespace Atlas.Application.DTOs;

public record VehicleDto(
    long Id,
    string LicensePlate,
    string Vin,
    string Make,
    string Model,
    int Year,
    string Type,
    string Status,
    decimal MaxWeightKg,
    decimal VolumeCubicMeters,
    double? CurrentLatitude,
    double? CurrentLongitude,
    DateTime? LastPositionUpdate
);

public record CreateVehicleDto(
    string LicensePlate,
    string Vin,
    string Make,
    string Model,
    int Year,
    string Type,
    decimal MaxWeightKg,
    decimal VolumeCubicMeters,
    string FuelType = "Diesel",
    decimal TankCapacityLiters = 0,
    string? GpsDeviceId = null,
    long OrganizationId = 0
);

public record UpdateVehicleDto(
    string LicensePlate,
    string Make,
    string Model,
    int Year,
    string Status,
    decimal MaxWeightKg,
    decimal VolumeCubicMeters,
    string? Notes = null
);
