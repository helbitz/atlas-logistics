using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Fleet;
using Atlas.Domain.Exceptions;
using FleetVehicleTelemetry = Atlas.Domain.Entities.Fleet.VehicleTelemetry;

namespace Atlas.Application.Features.Fleet.VehicleTelemetry.Commands.IngestVehicleTelemetry;

public record IngestVehicleTelemetryCommand(
    long VehicleId,
    double Latitude,
    double Longitude,
    decimal SpeedKmh = 0,
    int Heading = 0,
    decimal FuelLevelPercent = 0,
    bool IsEngineOn = true,
    bool IsIdle = false,
    decimal OdometerKm = 0,
    int EngineTemperatureCelsius = 0,
    string? IgnitionStatus = null
) : IRequest<IngestTelemetryResult>;

public record IngestTelemetryResult(
    long VehicleId,
    long OrganizationId,
    double Latitude,
    double Longitude,
    decimal SpeedKmh
);

public class IngestVehicleTelemetryValidator : AbstractValidator<IngestVehicleTelemetryCommand>
{
    public IngestVehicleTelemetryValidator()
    {
        RuleFor(x => x.VehicleId).GreaterThan(0);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.SpeedKmh).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Heading).InclusiveBetween(0, 360);
        RuleFor(x => x.FuelLevelPercent).InclusiveBetween(0, 100);
    }
}

public class IngestVehicleTelemetryHandler : IRequestHandler<IngestVehicleTelemetryCommand, IngestTelemetryResult>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public IngestVehicleTelemetryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IngestTelemetryResult> Handle(IngestVehicleTelemetryCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        // Scoped load: the caller may only ingest into a vehicle of its own organization.
        // A foreign or unknown id is reported the same way, so ids cannot be probed.
        // The entity stays tracked — its position is updated below.
        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == request.VehicleId && v.OrganizationId == organizationId, cancellationToken)
            ?? throw new NotFoundException("Vehicle", request.VehicleId);

        // Persist the telemetry sample
        var telemetry = new FleetVehicleTelemetry
        {
            VehicleId = vehicle.Id,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            SpeedKmh = request.SpeedKmh,
            Heading = request.Heading,
            FuelLevelPercent = request.FuelLevelPercent,
            IsEngineOn = request.IsEngineOn,
            IsIdle = request.IsIdle,
            OdometerKm = request.OdometerKm,
            EngineTemperatureCelsius = request.EngineTemperatureCelsius,
            IgnitionStatus = request.IgnitionStatus
        };
        _context.VehicleTelemetry.Add(telemetry);

        // Keep the vehicle's last-known position fresh for dashboards / map
        vehicle.CurrentLatitude = request.Latitude;
        vehicle.CurrentLongitude = request.Longitude;
        vehicle.LastPositionUpdate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new IngestTelemetryResult(
            vehicle.Id,
            // Broadcast on the caller's organization — the one the scoped load just verified.
            organizationId,
            request.Latitude,
            request.Longitude,
            request.SpeedKmh
        );
    }
}
