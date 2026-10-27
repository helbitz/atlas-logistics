using Microsoft.EntityFrameworkCore;
using Atlas.Application.Features.Vehicles.Commands.CreateVehicle;
using Atlas.Application.Tests;
using Xunit;

public class CreateVehicleCommandHandlerTests
{
    private static CreateVehicleCommand Command(string plate = "XYZ-789", string vin = "2T1BURHE0JC123456") =>
        new(
            LicensePlate: plate,
            Vin: vin,
            Make: "Toyota",
            Model: "Hiace",
            Year: 2021,
            Type: "Van",
            MaxWeightKg: 2000,
            VolumeCubicMeters: 9m
        );

    [Fact]
    public async Task Handle_persists_vehicle_and_returns_its_id()
    {
        await using var context = TestDb.NewContext();
        var handler = new CreateVehicleCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var newId = await handler.Handle(Command(), CancellationToken.None);

        Assert.True(newId > 0);
        var saved = await context.Vehicles.FirstOrDefaultAsync(v => v.Id == newId);
        Assert.NotNull(saved);
        Assert.Equal("XYZ-789", saved!.LicensePlate);
        Assert.Equal("2T1BURHE0JC123456", saved.Vin);
        Assert.Equal(Atlas.Domain.Enums.VehicleType.Van, saved.Type);
    }

    [Fact]
    public async Task Handle_takes_OrganizationId_from_the_caller_not_the_request()
    {
        await using var context = TestDb.NewContext();
        var handler = new CreateVehicleCommandHandler(context, new FakeCurrentUserService(organizationId: 42));

        // The command record no longer carries an OrganizationId at all: a value sent by a
        // client can no longer select the tenant the vehicle lands in.
        var newId = await handler.Handle(Command(plate: "ORG-1", vin: "3FA6P0HDXHR123456"), CancellationToken.None);

        var saved = await context.Vehicles.FindAsync(newId);
        Assert.NotNull(saved);
        Assert.Equal(42, saved!.OrganizationId);
    }

    [Fact]
    public async Task Handle_rejects_duplicate_plate_inside_the_same_organization()
    {
        await using var context = TestDb.NewContext();
        var handler = new CreateVehicleCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        await handler.Handle(Command(vin: "1HGCM82633A000001"), CancellationToken.None);

        var ex = await Assert.ThrowsAsync<Atlas.Domain.Exceptions.DomainException>(
            () => handler.Handle(Command(vin: "1HGCM82633A000002"), CancellationToken.None));
        Assert.Equal("DUPLICATE_LICENSE_PLATE", ex.Code);
    }

    [Fact]
    public async Task Handle_allows_the_same_plate_in_a_different_organization()
    {
        await using var context = TestDb.NewContext();
        var orgA = new CreateVehicleCommandHandler(context, new FakeCurrentUserService(organizationId: 1));
        var orgB = new CreateVehicleCommandHandler(context, new FakeCurrentUserService(organizationId: 2));

        var idA = await orgA.Handle(Command(vin: "1HGCM82633A100001"), CancellationToken.None);
        var idB = await orgB.Handle(Command(vin: "1HGCM82633A100002"), CancellationToken.None);

        Assert.NotEqual(idA, idB);
        Assert.Equal(2, await context.Vehicles.CountAsync());
    }

    [Fact]
    public async Task Handle_rejects_a_caller_with_no_organization()
    {
        await using var context = TestDb.NewContext();
        var handler = new CreateVehicleCommandHandler(context, new FakeCurrentUserService(organizationId: null));

        var ex = await Assert.ThrowsAsync<Atlas.Domain.Exceptions.DomainException>(
            () => handler.Handle(Command(), CancellationToken.None));
        Assert.Equal("NO_ORGANIZATION", ex.Code);
    }
}
