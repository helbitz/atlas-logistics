using Atlas.Application.Features.Vehicles.Commands.CreateVehicle;
using Atlas.Application.Features.Vehicles.Commands.UpdateVehicle;
using Atlas.Domain.Entities.Fleet;
using Atlas.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Atlas.Application.Tests;

/// <summary>
/// Business keys are unique per organization (plate) or globally (VIN). The database index is
/// the backstop; these checks produce the message the operator can act on. Update paths had
/// no check at all, which used to mean a 500 from the index once the index existed.
/// </summary>
public class VehicleUniquenessTests
{
    private static Vehicle NewVehicle(long id, long organizationId, string plate, string vin) => new()
    {
        Id = id,
        OrganizationId = organizationId,
        LicensePlate = plate,
        Vin = vin,
    };

    private static async Task<(TestDbContext ctx, CreateVehicleCommandHandler handler)> CreateHandler(long? org = 1)
    {
        var ctx = TestDb.NewContext();
        return (ctx, new CreateVehicleCommandHandler(ctx, new FakeCurrentUserService(org)));
    }

    [Fact]
    public async Task Create_stores_the_trimmed_key_it_checked()
    {
        var (ctx, handler) = await CreateHandler();

        var id = await handler.Handle(
            new CreateVehicleCommand("  ABC-123  ", "  1HGCM82633A004352  ", "Make", "Model", 2020, "Truck", 1_500m, 12m),
            CancellationToken.None);

        var vehicle = await ctx.Vehicles.SingleAsync(v => v.Id == id);
        Assert.Equal("ABC-123", vehicle.LicensePlate);
        Assert.Equal("1HGCM82633A004352", vehicle.Vin);
    }

    [Fact]
    public async Task Create_rejects_a_VIN_registered_by_another_organization()
    {
        var (ctx, handler) = await CreateHandler();
        ctx.Vehicles.Add(NewVehicle(100, organizationId: 2, "PLATE-X", "1HGCM82633A004352"));
        await ctx.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new CreateVehicleCommand("PLATE-1", "1hgcm82633a004352", "Make", "Model", 2020, "Truck", 1_500m, 12m),
            CancellationToken.None));

        Assert.Equal("DUPLICATE_VIN", error.Code);
    }

    [Fact]
    public async Task Update_rejects_a_plate_owned_by_another_vehicle_in_the_same_organization()
    {
        using var ctx = TestDb.NewContext();
        ctx.Vehicles.AddRange(
            NewVehicle(1, 1, "PLATE-1", "VIN-1"),
            NewVehicle(2, 1, "PLATE-2", "VIN-2"));
        await ctx.SaveChangesAsync();

        var handler = new UpdateVehicleCommandHandler(ctx, new FakeCurrentUserService(1));

        var error = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(new UpdateVehicleCommand(1, LicensePlate: "plate-2"), CancellationToken.None));

        Assert.Equal("DUPLICATE_LICENSE_PLATE", error.Code);
        Assert.Equal("PLATE-1", ctx.Vehicles.Single(v => v.Id == 1).LicensePlate);
    }

    [Fact]
    public async Task Update_allows_keeping_the_current_plate()
    {
        using var ctx = TestDb.NewContext();
        ctx.Vehicles.Add(NewVehicle(1, 1, "PLATE-1", "VIN-1"));
        await ctx.SaveChangesAsync();

        var handler = new UpdateVehicleCommandHandler(ctx, new FakeCurrentUserService(1));

        await handler.Handle(new UpdateVehicleCommand(1, LicensePlate: "PLATE-1", Make: "Volvo"), CancellationToken.None);

        Assert.Equal("Volvo", ctx.Vehicles.Single(v => v.Id == 1).Make);
    }

    [Fact]
    public async Task Update_allows_a_plate_another_organization_uses()
    {
        using var ctx = TestDb.NewContext();
        ctx.Vehicles.AddRange(
            NewVehicle(1, 1, "PLATE-1", "VIN-1"),
            NewVehicle(2, 2, "SHARED-PLATE", "VIN-2"));
        await ctx.SaveChangesAsync();

        var handler = new UpdateVehicleCommandHandler(ctx, new FakeCurrentUserService(1));

        await handler.Handle(new UpdateVehicleCommand(1, LicensePlate: "SHARED-PLATE"), CancellationToken.None);

        Assert.Equal("SHARED-PLATE", ctx.Vehicles.Single(v => v.Id == 1).LicensePlate);
    }

    [Fact]
    public async Task Update_rejects_a_VIN_taken_by_a_vehicle_in_another_organization()
    {
        using var ctx = TestDb.NewContext();
        ctx.Vehicles.AddRange(
            NewVehicle(1, 1, "PLATE-1", "VIN-1"),
            NewVehicle(2, 2, "PLATE-2", "VIN-TAKEN"));
        await ctx.SaveChangesAsync();

        var handler = new UpdateVehicleCommandHandler(ctx, new FakeCurrentUserService(1));

        var error = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(new UpdateVehicleCommand(1, Vin: "VIN-TAKEN"), CancellationToken.None));

        Assert.Equal("DUPLICATE_VIN", error.Code);
    }

    [Fact]
    public async Task Update_of_another_organization_s_vehicle_is_not_found()
    {
        using var ctx = TestDb.NewContext();
        ctx.Vehicles.Add(NewVehicle(1, 2, "PLATE-1", "VIN-1"));
        await ctx.SaveChangesAsync();

        var handler = new UpdateVehicleCommandHandler(ctx, new FakeCurrentUserService(1));

        var error = await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new UpdateVehicleCommand(1, Make: "Volvo"), CancellationToken.None));

        Assert.Equal("Vehicle", error.EntityName);
    }
}
