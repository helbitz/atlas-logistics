using MediatR;
using FluentValidation;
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

public class UpdateVehicleCommandValidator : AbstractValidator<UpdateVehicleCommand>
{
    public UpdateVehicleCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.LicensePlate).MaximumLength(20).When(x => x.LicensePlate != null);
        RuleFor(x => x.Vin).Length(17).When(x => x.Vin != null);
        RuleFor(x => x.Year).InclusiveBetween(1900, 2100).When(x => x.Year.HasValue);
        RuleFor(x => x.Type)
            .Must(BeValidEnum<Atlas.Domain.Enums.VehicleType>)
            .WithMessage("'{PropertyName}' must be a valid vehicle type.")
            .When(x => !string.IsNullOrEmpty(x.Type));
        RuleFor(x => x.Status)
            .Must(BeValidEnum<Atlas.Domain.Enums.VehicleStatus>)
            .WithMessage("'{PropertyName}' must be a valid vehicle status.")
            .When(x => !string.IsNullOrEmpty(x.Status));
    }

    private static bool BeValidEnum<TEnum>(string? value) where TEnum : struct, Enum
        => !string.IsNullOrEmpty(value) && Enum.TryParse<TEnum>(value, ignoreCase: true, out _);
}

public class UpdateVehicleCommandHandler : IRequestHandler<UpdateVehicleCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateVehicleCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(UpdateVehicleCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == request.Id && v.OrganizationId == organizationId, cancellationToken);
        
        if (vehicle == null || vehicle.IsDeleted)
            throw new Atlas.Domain.Exceptions.NotFoundException("Vehicle", request.Id);

        // Uniqueness is enforced in the database, but the database says "unique violation"
        // while the operator needs "that plate belongs to another vehicle". Checking here
        // turns the collision into a 400 with a usable message; the index still catches the
        // two-requests-at-once race. Comparisons use ToLower() because EF Core cannot
        // translate string.Equals(…, StringComparison) to SQL.
        if (!string.IsNullOrWhiteSpace(request.LicensePlate))
        {
            var plate = request.LicensePlate.Trim();
            if (!string.Equals(plate, vehicle.LicensePlate, StringComparison.OrdinalIgnoreCase) &&
                await _context.Vehicles.AnyAsync(
                    v => v.Id != vehicle.Id
                         && v.OrganizationId == organizationId
                         && v.LicensePlate.ToLower() == plate.ToLower(),
                    cancellationToken))
                throw new Atlas.Domain.Exceptions.DomainException(
                    "DUPLICATE_LICENSE_PLATE",
                    $"A vehicle with license plate '{plate}' already exists in this organization.");
        }

        if (!string.IsNullOrWhiteSpace(request.Vin))
        {
            var vin = request.Vin.Trim();
            if (!string.Equals(vin, vehicle.Vin, StringComparison.OrdinalIgnoreCase) &&
                await _context.Vehicles.AnyAsync(
                    v => v.Id != vehicle.Id && v.Vin.ToLower() == vin.ToLower(), cancellationToken))
                throw new Atlas.Domain.Exceptions.DomainException(
                    "DUPLICATE_VIN",
                    $"A vehicle with VIN '{vin}' is already registered.");
        }

        if (!string.IsNullOrWhiteSpace(request.LicensePlate)) vehicle.LicensePlate = request.LicensePlate.Trim();
        if (!string.IsNullOrWhiteSpace(request.Vin)) vehicle.Vin = request.Vin.Trim();
        if (!string.IsNullOrEmpty(request.Make)) vehicle.Make = request.Make;
        if (!string.IsNullOrEmpty(request.Model)) vehicle.Model = request.Model;
        if (request.Year.HasValue) vehicle.Year = request.Year.Value;
        
        if (!string.IsNullOrEmpty(request.Type) &&
            Enum.TryParse<Atlas.Domain.Enums.VehicleType>(request.Type, ignoreCase: true, out var type))
            vehicle.Type = type;
            
        if (!string.IsNullOrEmpty(request.Status) &&
            Enum.TryParse<Atlas.Domain.Enums.VehicleStatus>(request.Status, ignoreCase: true, out var status))
            vehicle.Status = status;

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
