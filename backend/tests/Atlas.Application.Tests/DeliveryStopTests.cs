using Microsoft.EntityFrameworkCore;
using Atlas.Application.Features.Deliveries.Commands.CreateDeliveryStop;
using Atlas.Application.Features.Deliveries.Commands.DeleteDeliveryStop;
using Atlas.Application.Features.Deliveries.Commands.UpdateDeliveryStop;
using Atlas.Application.Features.Deliveries.Queries.GetDeliveryStops;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Dispatch;
using Atlas.Domain.Enums;
using Atlas.Domain.Exceptions;
using Xunit;

namespace Atlas.Application.Tests;

/// <summary>
/// Cover for the delivery-stop CRUD endpoints. A stop has no OrganizationId of its own,
/// so every access must be proven through its parent delivery — a stop of another
/// tenant's delivery must be indistinguishable from one that does not exist.
/// </summary>
public class DeliveryStopTests
{
    private static Delivery SeedDelivery(TestDbContext context, long organizationId, string tracking)
    {
        var delivery = new Delivery
        {
            OrganizationId = organizationId,
            TrackingNumber = tracking,
            Status = DeliveryStatus.Pending,
            ScheduledPickupDate = new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc),
            ScheduledDeliveryDate = new DateTime(2026, 11, 2, 8, 0, 0, DateTimeKind.Utc),
            CustomerId = 1,
            DeliveryType = "Standard",
        };
        context.Deliveries.Add(delivery);
        context.SaveChanges();
        return delivery;
    }

    private static DeliveryStop SeedStop(TestDbContext context, long deliveryId, int sequence, string city = "Reno")
    {
        var stop = new DeliveryStop
        {
            DeliveryId = deliveryId,
            StopSequence = sequence,
            AddressLine1 = $"{sequence} Main St",
            City = city,
            StateProvince = "NV",
            PostalCode = "89501",
            Country = "US",
            Latitude = 39.5,
            Longitude = -119.8,
            PackagesTotal = 1,
        };
        context.DeliveryStops.Add(stop);
        context.SaveChanges();
        return stop;
    }

    private static CreateDeliveryStopCommand StopCommand(long deliveryId, int? sequence = null) => new(
        DeliveryId: deliveryId,
        AddressLine1: "55 Depot Way",
        City: "Sparks",
        StateProvince: "NV",
        PostalCode: "89431",
        Latitude: 39.53,
        Longitude: -119.53,
        StopSequence: sequence);

    // ---- list ----

    [Fact]
    public async Task GetStops_hides_another_tenants_delivery()
    {
        await using var context = TestDb.NewContext();
        var otherOrgDelivery = SeedDelivery(context, organizationId: 2, tracking: "DLV-B1");
        SeedStop(context, otherOrgDelivery.Id, sequence: 1);

        var handler = new GetDeliveryStopsQueryHandler(context, new FakeCurrentUserService(organizationId: 1));

        var ex = await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new GetDeliveryStopsQuery(otherOrgDelivery.Id), CancellationToken.None));
        Assert.Equal("Delivery", ex.EntityName);
    }

    [Fact]
    public async Task GetStops_rejects_a_caller_with_no_organization()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");

        var handler = new GetDeliveryStopsQueryHandler(context, new FakeCurrentUserService(organizationId: null));

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(new GetDeliveryStopsQuery(delivery.Id), CancellationToken.None));
        Assert.Equal("NO_ORGANIZATION", ex.Code);
    }

    [Fact]
    public async Task GetStops_lists_only_the_requested_delivery_in_sequence_order()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");
        var other = SeedDelivery(context, organizationId: 1, tracking: "DLV-A2");
        SeedStop(context, delivery.Id, sequence: 2, city: "Second");
        SeedStop(context, delivery.Id, sequence: 1, city: "First");
        SeedStop(context, other.Id, sequence: 1, city: "Elsewhere");

        var handler = new GetDeliveryStopsQueryHandler(context, new FakeCurrentUserService(organizationId: 1));

        var stops = await handler.Handle(new GetDeliveryStopsQuery(delivery.Id), CancellationToken.None);

        Assert.Equal(2, stops.Count);
        Assert.Equal(new[] { 1, 2 }, stops.Select(s => s.StopSequence));
        Assert.Equal(new[] { "First", "Second" }, stops.Select(s => s.City));
    }

    // ---- create ----

    [Fact]
    public async Task CreateStop_defaults_to_the_next_free_sequence()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");
        SeedStop(context, delivery.Id, sequence: 1);
        SeedStop(context, delivery.Id, sequence: 2);

        var handler = new CreateDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var thirdId = await handler.Handle(StopCommand(delivery.Id), CancellationToken.None);
        var fourthId = await handler.Handle(StopCommand(delivery.Id), CancellationToken.None);

        var third = await context.DeliveryStops.AsNoTracking().FirstAsync(s => s.Id == thirdId);
        var fourth = await context.DeliveryStops.AsNoTracking().FirstAsync(s => s.Id == fourthId);
        Assert.Equal(3, third.StopSequence);
        Assert.Equal(4, fourth.StopSequence);
    }

    [Fact]
    public async Task CreateStop_defaults_to_sequence_one_for_an_empty_delivery()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");

        var handler = new CreateDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var stopId = await handler.Handle(StopCommand(delivery.Id), CancellationToken.None);

        Assert.Equal(1, (await context.DeliveryStops.AsNoTracking().FirstAsync(s => s.Id == stopId)).StopSequence);
    }

    [Fact]
    public async Task CreateStop_rejects_a_duplicate_sequence_for_the_same_delivery()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");
        SeedStop(context, delivery.Id, sequence: 2);

        var handler = new CreateDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(StopCommand(delivery.Id, sequence: 2), CancellationToken.None));
        Assert.Equal("DUPLICATE_STOP_SEQUENCE", ex.Code);
        Assert.Equal(1, await context.DeliveryStops.CountAsync(s => s.DeliveryId == delivery.Id));
    }

    [Fact]
    public async Task CreateStop_hides_another_tenants_delivery()
    {
        await using var context = TestDb.NewContext();
        var otherOrgDelivery = SeedDelivery(context, organizationId: 2, tracking: "DLV-B1");

        var handler = new CreateDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var ex = await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(StopCommand(otherOrgDelivery.Id), CancellationToken.None));
        Assert.Equal("Delivery", ex.EntityName);
        Assert.Equal(0, await context.DeliveryStops.CountAsync(s => s.DeliveryId == otherOrgDelivery.Id));
    }

    [Fact]
    public async Task CreateStop_rejects_a_caller_with_no_organization()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");

        var handler = new CreateDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: null));

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(StopCommand(delivery.Id), CancellationToken.None));
        Assert.Equal("NO_ORGANIZATION", ex.Code);
    }

    // ---- update ----

    [Fact]
    public async Task UpdateStop_cannot_touch_another_tenants_delivery_stop()
    {
        await using var context = TestDb.NewContext();
        var otherOrgDelivery = SeedDelivery(context, organizationId: 2, tracking: "DLV-B1");
        var stop = SeedStop(context, otherOrgDelivery.Id, sequence: 1);

        var handler = new UpdateDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var ex = await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new UpdateDeliveryStopCommand(otherOrgDelivery.Id, stop.Id, City: "Hijacked"), CancellationToken.None));
        Assert.Equal("Delivery", ex.EntityName);

        Assert.Equal("Reno", (await context.DeliveryStops.AsNoTracking().FirstAsync(s => s.Id == stop.Id)).City);
    }

    [Fact]
    public async Task UpdateStop_requires_the_stop_to_belong_to_the_route_delivery()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");
        var otherDelivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A2");
        var foreignStop = SeedStop(context, otherDelivery.Id, sequence: 1);

        var handler = new UpdateDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        // Same tenant, wrong parent: still not found — a stop is only addressable via its delivery.
        var ex = await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new UpdateDeliveryStopCommand(delivery.Id, foreignStop.Id, City: "Wrong Parent"), CancellationToken.None));
        Assert.Equal("DeliveryStop", ex.EntityName);
    }

    [Fact]
    public async Task UpdateStop_rejects_a_sequence_taken_by_another_stop()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");
        var first = SeedStop(context, delivery.Id, sequence: 1);
        SeedStop(context, delivery.Id, sequence: 2);

        var handler = new UpdateDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var ex = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateDeliveryStopCommand(delivery.Id, first.Id, StopSequence: 2), CancellationToken.None));
        Assert.Equal("DUPLICATE_STOP_SEQUENCE", ex.Code);

        Assert.Equal(1, (await context.DeliveryStops.AsNoTracking().FirstAsync(s => s.Id == first.Id)).StopSequence);
    }

    [Fact]
    public async Task UpdateStop_allows_a_stop_to_keep_its_own_sequence()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");
        var stop = SeedStop(context, delivery.Id, sequence: 2);

        var handler = new UpdateDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        Assert.True(await handler.Handle(
            new UpdateDeliveryStopCommand(delivery.Id, stop.Id, StopSequence: 2, City: "Reno East"), CancellationToken.None));

        var updated = await context.DeliveryStops.AsNoTracking().FirstAsync(s => s.Id == stop.Id);
        Assert.Equal(2, updated.StopSequence);
        Assert.Equal("Reno East", updated.City);
        Assert.Equal("89501", updated.PostalCode); // untouched fields survive
    }

    [Fact]
    public async Task UpdateStop_rejects_a_caller_with_no_organization()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");
        var stop = SeedStop(context, delivery.Id, sequence: 1);

        var handler = new UpdateDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: null));

        var ex = await Assert.ThrowsAsync<DomainException>(() => handler.Handle(
            new UpdateDeliveryStopCommand(delivery.Id, stop.Id, City: "Nope"), CancellationToken.None));
        Assert.Equal("NO_ORGANIZATION", ex.Code);
    }

    // ---- delete ----

    [Fact]
    public async Task DeleteStop_cannot_touch_another_tenants_delivery_stop()
    {
        await using var context = TestDb.NewContext();
        var otherOrgDelivery = SeedDelivery(context, organizationId: 2, tracking: "DLV-B1");
        var stop = SeedStop(context, otherOrgDelivery.Id, sequence: 1);

        var handler = new DeleteDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var ex = await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new DeleteDeliveryStopCommand(otherOrgDelivery.Id, stop.Id), CancellationToken.None));
        Assert.Equal("Delivery", ex.EntityName);

        Assert.NotNull(await context.DeliveryStops.AsNoTracking().FirstOrDefaultAsync(s => s.Id == stop.Id));
    }

    [Fact]
    public async Task DeleteStop_removes_the_row()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");
        var doomed = SeedStop(context, delivery.Id, sequence: 1);
        var kept = SeedStop(context, delivery.Id, sequence: 2);

        var handler = new DeleteDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        Assert.True(await handler.Handle(new DeleteDeliveryStopCommand(delivery.Id, doomed.Id), CancellationToken.None));

        // A BaseEntity, not soft-deletable: the row is gone.
        Assert.Null(await context.DeliveryStops.AsNoTracking().FirstOrDefaultAsync(s => s.Id == doomed.Id));
        Assert.NotNull(await context.DeliveryStops.AsNoTracking().FirstOrDefaultAsync(s => s.Id == kept.Id));
    }

    [Fact]
    public async Task DeleteStop_rejects_a_caller_with_no_organization()
    {
        await using var context = TestDb.NewContext();
        var delivery = SeedDelivery(context, organizationId: 1, tracking: "DLV-A1");
        var stop = SeedStop(context, delivery.Id, sequence: 1);

        var handler = new DeleteDeliveryStopCommandHandler(context, new FakeCurrentUserService(organizationId: null));

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(new DeleteDeliveryStopCommand(delivery.Id, stop.Id), CancellationToken.None));
        Assert.Equal("NO_ORGANIZATION", ex.Code);
    }
}
