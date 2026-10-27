using Microsoft.EntityFrameworkCore;
using Atlas.Application.Features.Fleet.VehicleTelemetry.Commands.IngestVehicleTelemetry;
using Atlas.Application.Features.Vehicles.Commands.DeleteVehicle;
using Atlas.Application.Features.Vehicles.Commands.UpdateVehicle;
using Atlas.Application.Features.Vehicles.Queries.GetVehicleById;
using Atlas.Application.Features.Vehicles.Queries.GetVehicles;
using Atlas.Application.Interfaces;
using Atlas.Application.Tests;
using Atlas.Domain.Entities.Fleet;
using Atlas.Domain.Exceptions;
using Xunit;

namespace Atlas.Application.Tests;

/// <summary>
/// Regression cover for the tenant-isolation work: before it, every query accepted a
/// client-supplied OrganizationId and no handler filtered by tenant, so any authenticated
/// user could read and mutate any other organization's fleet.
/// </summary>
public class TenantIsolationTests
{
    private static Vehicle SeedVehicle(TestDbContext context, long organizationId, string plate)
    {
        var vehicle = new Vehicle
        {
            OrganizationId = organizationId,
            LicensePlate = plate,
            Vin = $"VIN{organizationId}{plate}",
            Make = "Mercedes",
            Model = "Sprinter",
            Year = 2022,
            Type = Atlas.Domain.Enums.VehicleType.Truck,
            Status = Atlas.Domain.Enums.VehicleStatus.Active,
            MaxWeightKg = 1500m,
            VolumeCubicMeters = 10m,
        };
        context.Vehicles.Add(vehicle);
        context.SaveChanges();
        return vehicle;
    }

    [Fact]
    public async Task GetVehicles_returns_only_the_callers_organization()
    {
        await using var context = TestDb.NewContext();
        SeedVehicle(context, organizationId: 1, "A-1");
        SeedVehicle(context, organizationId: 1, "A-2");
        SeedVehicle(context, organizationId: 2, "B-1");

        var handler = new GetVehiclesQueryHandler(context, new FakeCurrentUserService(organizationId: 1));

        var result = await handler.Handle(new GetVehiclesQuery(), CancellationToken.None);

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, item => Assert.StartsWith("A-", item.LicensePlate));
    }

    [Fact]
    public async Task GetVehicles_clamps_a_pathological_page_size()
    {
        await using var context = TestDb.NewContext();
        SeedVehicle(context, organizationId: 1, "A-1");

        var handler = new GetVehiclesQueryHandler(context, new FakeCurrentUserService(organizationId: 1));

        var result = await handler.Handle(new GetVehiclesQuery(PageSize: 100_000), CancellationToken.None);

        Assert.Equal(Atlas.Application.Pagination.MaxPageSize, result.PageSize);
    }

    [Fact]
    public async Task GetVehicleById_hides_another_tenants_vehicle()
    {
        await using var context = TestDb.NewContext();
        var otherOrgVehicle = SeedVehicle(context, organizationId: 2, "B-1");

        var handler = new GetVehicleByIdQueryHandler(context, new FakeCurrentUserService(organizationId: 1));

        // A foreign id must look exactly like a missing one — no existence leak.
        var ex = await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new GetVehicleByIdQuery(otherOrgVehicle.Id), CancellationToken.None));
        Assert.Equal("Vehicle", ex.EntityName);
    }

    [Fact]
    public async Task UpdateVehicle_cannot_touch_another_tenants_vehicle()
    {
        await using var context = TestDb.NewContext();
        var otherOrgVehicle = SeedVehicle(context, organizationId: 2, "B-1");

        var handler = new UpdateVehicleCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new UpdateVehicleCommand(otherOrgVehicle.Id, Make: "Stolen"), CancellationToken.None));

        Assert.Equal("Mercedes", (await context.Vehicles.AsNoTracking().FirstAsync(v => v.Id == otherOrgVehicle.Id)).Make);
    }

    [Fact]
    public async Task DeleteVehicle_cannot_touch_another_tenants_vehicle()
    {
        await using var context = TestDb.NewContext();
        var otherOrgVehicle = SeedVehicle(context, organizationId: 2, "B-1");

        var handler = new DeleteVehicleCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new DeleteVehicleCommand(otherOrgVehicle.Id), CancellationToken.None));

        Assert.False((await context.Vehicles.AsNoTracking().FirstAsync(v => v.Id == otherOrgVehicle.Id)).IsDeleted);
    }

    [Fact]
    public async Task Telemetry_ingest_requires_ownership_of_the_vehicle()
    {
        await using var context = TestDb.NewContext();
        var otherOrgVehicle = SeedVehicle(context, organizationId: 2, "B-1");

        var handler = new IngestVehicleTelemetryHandler(context, new FakeCurrentUserService(organizationId: 1));

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new IngestVehicleTelemetryCommand(otherOrgVehicle.Id, 40.71, -74.0), CancellationToken.None));
    }

    [Fact]
    public async Task Telemetry_ingest_broadcasts_the_owners_organization()
    {
        await using var context = TestDb.NewContext();
        var vehicle = SeedVehicle(context, organizationId: 7, "G-1");

        var handler = new IngestVehicleTelemetryHandler(context, new FakeCurrentUserService(organizationId: 7));

        var result = await handler.Handle(
            new IngestVehicleTelemetryCommand(vehicle.Id, 40.71, -74.0), CancellationToken.None);

        // The hub group is derived from this value — it must be the verified owner,
        // never anything the caller could influence.
        Assert.Equal(7, result.OrganizationId);
    }

    [Fact]
    public void A_caller_without_an_organization_cannot_be_scoped()
    {
        var user = new FakeCurrentUserService(organizationId: null);

        var ex = Assert.Throws<DomainException>(() => user.RequireOrganizationId());
        Assert.Equal("NO_ORGANIZATION", ex.Code);
    }
}
