using Microsoft.EntityFrameworkCore;
using Atlas.Application.Features.Vehicles.Commands.CreateVehicle;
using Atlas.Application.Tests;
using Xunit;

public class CreateVehicleCommandHandlerTests
{
    private static TestDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var ctx = new TestDbContext(options);
        ctx.Database.EnsureCreated();
        return ctx;
    }

    [Fact]
    public async Task Handle_persists_vehicle_and_returns_its_id()
    {
        // Arrange
        await using var context = NewContext();
        var handler = new CreateVehicleCommandHandler(context);

        var command = new CreateVehicleCommand(
            LicensePlate: "XYZ-789",
            Vin: "2T1BURHE0JC123456",
            Make: "Toyota",
            Model: "Hiace",
            Year: 2021,
            Type: "Van",
            MaxWeightKg: 2000,
            VolumeCubicMeters: 9m
        );

        // Act
        var newId = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(newId > 0);
        var saved = await context.Vehicles.FirstOrDefaultAsync(v => v.Id == newId);
        Assert.NotNull(saved);
        Assert.Equal("XYZ-789", saved!.LicensePlate);
        Assert.Equal("2T1BURHE0JC123456", saved.Vin);
        Assert.Equal(Atlas.Domain.Enums.VehicleType.Van, saved.Type);
    }

    [Fact]
    public async Task Handle_sets_OrganizationId_from_command()
    {
        await using var context = NewContext();
        var handler = new CreateVehicleCommandHandler(context);

        var command = new CreateVehicleCommand(
            LicensePlate: "ORG-1",
            Vin: "3FA6P0HDXHR123456",
            Make: "Ford",
            Model: "Focus",
            Year: 2020,
            Type: "Car",
            MaxWeightKg: 1200,
            VolumeCubicMeters: 4m,
            OrganizationId: 42
        );

        var newId = await handler.Handle(command, CancellationToken.None);
        var saved = await context.Vehicles.FindAsync(newId);
        Assert.NotNull(saved);
        Assert.Equal(42, saved!.OrganizationId);
    }
}
