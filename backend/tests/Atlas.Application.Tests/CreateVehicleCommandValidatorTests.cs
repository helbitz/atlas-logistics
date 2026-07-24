using FluentValidation;
using FluentValidation.Results;
using Xunit;
using Atlas.Application.Features.Vehicles.Commands.CreateVehicle;

namespace Atlas.Application.Tests;

public class CreateVehicleCommandValidatorTests
{
    private static ValidationResult Validate(CreateVehicleCommand command)
        => new CreateVehicleCommandValidator().Validate(command);

    private static CreateVehicleCommand ValidCommand(string type = "Truck") => new(
        LicensePlate: "ABC-123",
        Vin: "1HGCM82633A004352",
        Make: "Ford",
        Model: "Transit",
        Year: 2022,
        Type: type,
        MaxWeightKg: 3500,
        VolumeCubicMeters: 12.5m
    );

    [Fact]
    public void Valid_command_passes_validation()
    {
        var result = Validate(ValidCommand());
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("XYZ")]   // too short (must be 17)
    [InlineData("")]
    public void Invalid_VIN_fails_validation(string vin)
    {
        var result = Validate(ValidCommand() with { Vin = vin });
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateVehicleCommand.Vin));
    }

    [Theory]
    [InlineData("Spaceship")]   // not a real VehicleType
    [InlineData("banana")]
    public void Invalid_Type_enum_fails_validation(string type)
    {
        // This is the regression guard for Point 8: a bad enum string must surface as a
        // clean validation error (400) and never reach Enum.Parse (which would 500).
        var result = Validate(ValidCommand(type));
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateVehicleCommand.Type));
    }

    [Fact]
    public void Valid_Type_enum_case_insensitive_passes()
    {
        var result = Validate(ValidCommand("truck"));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Negative_weight_fails_validation()
    {
        var result = Validate(ValidCommand() with { MaxWeightKg = -1 });
        Assert.False(result.IsValid);
    }
}
