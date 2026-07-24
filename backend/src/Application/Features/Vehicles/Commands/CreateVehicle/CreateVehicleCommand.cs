using MediatR;
using FluentValidation;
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
    string? GpsDeviceId = null,
    long OrganizationId = 0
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

    public CreateVehicleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<long> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
    {
        var vehicle = new Atlas.Domain.Entities.Fleet.Vehicle
        {
            LicensePlate = request.LicensePlate,
            Vin = request.Vin,
            Make = request.Make,
            Model = request.Model,
            Year = request.Year,
            Type = (Atlas.Domain.Enums.VehicleType)Enum.Parse(typeof(Atlas.Domain.Enums.VehicleType), request.Type, ignoreCase: true),
            MaxWeightKg = request.MaxWeightKg,
            VolumeCubicMeters = request.VolumeCubicMeters,
            FuelType = request.FuelType,
            TankCapacityLiters = request.TankCapacityLiters,
            GpsDeviceId = request.GpsDeviceId,
            OrganizationId = request.OrganizationId,
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync(cancellationToken);
        return vehicle.Id;
    }
}
