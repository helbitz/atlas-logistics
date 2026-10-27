using MediatR;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Vehicles.Commands.CreateVehicle;

public record CreateVehicleCommand(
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
    string? GpsDeviceId = null
) : IRequest<long>;

public class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
{
    public CreateVehicleCommandValidator()
    {
        RuleFor(x => x.LicensePlate).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Vin).NotEmpty().Length(17);
        RuleFor(x => x.Make).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Year).InclusiveBetween(1900, 2100);
        RuleFor(x => x.MaxWeightKg).GreaterThan(0);
        RuleFor(x => x.Type)
            .Must(BeValidEnum<Atlas.Domain.Enums.VehicleType>)
            .WithMessage("'{PropertyName}' must be a valid vehicle type (e.g. Truck, Van, CargoBike).")
            .When(x => !string.IsNullOrEmpty(x.Type));
    }

    private static bool BeValidEnum<TEnum>(string? value) where TEnum : struct, Enum
        => !string.IsNullOrEmpty(value) && Enum.TryParse<TEnum>(value, ignoreCase: true, out _);
}

public class CreateVehicleCommandHandler : IRequestHandler<CreateVehicleCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateVehicleCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<long> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var plate = request.LicensePlate.Trim();
        // ToLower() on both sides, not string.Equals(..., StringComparison): EF Core cannot
        // translate the three-argument overload, so on PostgreSQL the first version throws a
        // translation error at runtime — the InMemory provider used by the tests evaluates it
        // in memory and never notices.
        if (await _context.Vehicles.AnyAsync(
                v => v.OrganizationId == organizationId
                     && v.LicensePlate.ToLower() == plate.ToLower(),
                cancellationToken))
            throw new Atlas.Domain.Exceptions.DomainException(
                "DUPLICATE_LICENSE_PLATE",
                $"A vehicle with license plate '{plate}' already exists in this organization.");

        // VIN is unique across the whole installation (a VIN is manufactured unique), unlike
        // the plate, which is unique per organization. Same ToLower() comparison as the plate:
        // the VIN check must stay case-insensitive, or re-registering "1hgcm…" slips past a
        // stored "1HGCM…" and only the database index catches it (as a 500).
        var vin = request.Vin.Trim();
        if (await _context.Vehicles.AnyAsync(
                v => v.Vin.ToLower() == vin.ToLower(), cancellationToken))
            throw new Atlas.Domain.Exceptions.DomainException(
                "DUPLICATE_VIN",
                $"A vehicle with VIN '{vin}' is already registered.");

        var vehicle = new Atlas.Domain.Entities.Fleet.Vehicle
        {
            LicensePlate = plate,
            Vin = vin,
            Make = request.Make,
            Model = request.Model,
            Year = request.Year,
            Type = (Atlas.Domain.Enums.VehicleType)Enum.Parse(typeof(Atlas.Domain.Enums.VehicleType), request.Type, ignoreCase: true),
            MaxWeightKg = request.MaxWeightKg,
            VolumeCubicMeters = request.VolumeCubicMeters,
            FuelType = request.FuelType,
            TankCapacityLiters = request.TankCapacityLiters,
            GpsDeviceId = request.GpsDeviceId,
            OrganizationId = organizationId,
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync(cancellationToken);
        return vehicle.Id;
    }
}
