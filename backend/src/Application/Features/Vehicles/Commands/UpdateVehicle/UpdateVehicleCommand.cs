using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Vehicles.Commands.UpdateVehicle;

public record UpdateVehicleCommand(
    long Id,
    string? LicensePlate = null,
    string? Vin = null,
    string? Make = null,
    string? Model = null,
    int? Year = null,
    string? Type = null,
    string? Status = null,
    decimal? MaxWeightKg = null,
    decimal? VolumeCubicMeters = null,
    string? FuelType = null,
    decimal? TankCapacityLiters = null,
    string? GpsDeviceId = null,
    double? CurrentLatitude = null,
    double? CurrentLongitude = null,
    string? Notes = null,
    string? PhotoUrl = null
) : IRequest<bool>;

public class UpdateVehicleCommandHandler : IRequestHandler<UpdateVehicleCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateVehicleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateVehicleCommand request, CancellationToken cancellationToken)
    {
        var vehicle = await _context.Vehicles.FindAsync(request.Id);
        
        if (vehicle == null || vehicle.IsDeleted)
            throw new Atlas.Domain.Exceptions.NotFoundException("Vehicle", request.Id);

        if (!string.IsNullOrEmpty(request.LicensePlate)) vehicle.LicensePlate = request.LicensePlate;
        if (!string.IsNullOrEmpty(request.Vin)) vehicle.Vin = request.Vin;
        if (!string.IsNullOrEmpty(request.Make)) vehicle.Make = request.Make;
        if (!string.IsNullOrEmpty(request.Model)) vehicle.Model = request.Model;
        if (request.Year.HasValue) vehicle.Year = request.Year.Value;
        
        if (!string.IsNullOrEmpty(request.Type))
            vehicle.Type = Enum.Parse<Atlas.Domain.Enums.VehicleType>(request.Type, ignoreCase: true);
            
        if (!string.IsNullOrEmpty(request.Status))
            vehicle.Status = Enum.Parse<Atlas.Domain.Enums.VehicleStatus>(request.Status, ignoreCase: true);

        if (request.MaxWeightKg.HasValue) vehicle.MaxWeightKg = request.MaxWeightKg.Value;
        if (request.VolumeCubicMeters.HasValue) vehicle.VolumeCubicMeters = request.VolumeCubicMeters.Value;
        if (!string.IsNullOrEmpty(request.FuelType)) vehicle.FuelType = request.FuelType;
        if (request.TankCapacityLiters.HasValue) vehicle.TankCapacityLiters = request.TankCapacityLiters.Value;
        if (request.GpsDeviceId != null) vehicle.GpsDeviceId = request.GpsDeviceId;
        if (request.CurrentLatitude.HasValue) vehicle.CurrentLatitude = request.CurrentLatitude.Value;
        if (request.CurrentLongitude.HasValue) vehicle.CurrentLongitude = request.CurrentLongitude.Value;
        if (request.Notes != null) vehicle.Notes = request.Notes;
        if (request.PhotoUrl != null) vehicle.PhotoUrl = request.PhotoUrl;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
