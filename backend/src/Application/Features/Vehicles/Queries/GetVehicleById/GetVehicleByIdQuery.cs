using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Vehicles.Queries.GetVehicleById;

public record GetVehicleByIdQuery(long Id) : IRequest<VehicleDetailDto>;

public record VehicleDetailDto(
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
    string FuelType,
    decimal TankCapacityLiters,
    string? GpsDeviceId,
    double? CurrentLatitude,
    double? CurrentLongitude,
    DateTime? LastPositionUpdate,
    string? Notes,
    string? PhotoUrl,
    long OrganizationId,
    DateTime CreatedAt
);

public class GetVehicleByIdQueryHandler : IRequestHandler<GetVehicleByIdQuery, VehicleDetailDto>
{
    private readonly IApplicationDbContext _context;

    public GetVehicleByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<VehicleDetailDto> Handle(GetVehicleByIdQuery request, CancellationToken cancellationToken)
    {
        var vehicle = await _context.Vehicles.AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == request.Id, cancellationToken);

        if (vehicle == null)
            throw new Atlas.Domain.Exceptions.NotFoundException("Vehicle", request.Id);

        return new VehicleDetailDto(
            vehicle.Id,
            vehicle.LicensePlate,
            vehicle.Vin,
            vehicle.Make,
            vehicle.Model,
            vehicle.Year,
            vehicle.Type.ToString(),
            vehicle.Status.ToString(),
            vehicle.MaxWeightKg,
            vehicle.VolumeCubicMeters,
            vehicle.FuelType,
            vehicle.TankCapacityLiters,
            vehicle.GpsDeviceId,
            vehicle.CurrentLatitude,
            vehicle.CurrentLongitude,
            vehicle.LastPositionUpdate,
            vehicle.Notes,
            vehicle.PhotoUrl,
            vehicle.OrganizationId,
            vehicle.CreatedAt
        );
    }
}
