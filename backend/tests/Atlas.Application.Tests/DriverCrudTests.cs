using Microsoft.EntityFrameworkCore;
using Atlas.Application.Features.Drivers.Commands.CreateDriver;
using Atlas.Application.Features.Drivers.Commands.DeleteDriver;
using Atlas.Application.Features.Drivers.Commands.UpdateDriver;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Fleet;
using Atlas.Domain.Enums;
using Atlas.Domain.Exceptions;
using Xunit;

namespace Atlas.Application.Tests;

/// <summary>
/// Cover for the driver update/delete gap: the frontend edits and deletes drivers, and
/// these handlers are the tenant-scoped endpoints behind it.
/// </summary>
public class DriverCrudTests
{
    private static DriverProfile SeedDriver(TestDbContext context, long organizationId, string license)
    {
        var driver = new DriverProfile
        {
            OrganizationId = organizationId,
            EmployeeNumber = $"DRV-TEST-{license}",
            Status = DriverStatus.Available,
            LicenseNumber = license,
            LicenseClass = "CDL-A",
            LicenseIssuedDate = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            LicenseExpiryDate = new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            DateOfBirth = new DateTime(1990, 5, 5, 0, 0, 0, DateTimeKind.Utc),
            SafetyScore = 100m,
        };
        context.Drivers.Add(driver);
        context.SaveChanges();
        return driver;
    }

    [Fact]
    public async Task UpdateDriver_cannot_touch_another_tenants_driver()
    {
        await using var context = TestDb.NewContext();
        var otherOrgDriver = SeedDriver(context, organizationId: 2, license: "B-100");

        var handler = new UpdateDriverCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        // A foreign id must look exactly like a missing one — no existence leak.
        var ex = await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(
            new UpdateDriverCommand(otherOrgDriver.Id, LicenseClass: "Stolen"), CancellationToken.None));
        Assert.Equal("Driver", ex.EntityName);

        var stored = await context.Drivers.AsNoTracking().FirstAsync(d => d.Id == otherOrgDriver.Id);
        Assert.Equal("CDL-A", stored.LicenseClass);
    }

    [Fact]
    public async Task UpdateDriver_changes_only_the_targeted_drivers_fields()
    {
        await using var context = TestDb.NewContext();
        var first = SeedDriver(context, organizationId: 1, license: "A-100");
        var second = SeedDriver(context, organizationId: 1, license: "A-200");

        var handler = new UpdateDriverCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var result = await handler.Handle(new UpdateDriverCommand(
            first.Id,
            LicenseNumber: "A-101",
            LicenseExpiryDate: new DateTime(2031, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            Status: "OnDuty"), CancellationToken.None);

        Assert.True(result);

        var updated = await context.Drivers.AsNoTracking().FirstAsync(d => d.Id == first.Id);
        Assert.Equal("A-101", updated.LicenseNumber);
        Assert.Equal(new DateTime(2031, 6, 1, 0, 0, 0, DateTimeKind.Utc), updated.LicenseExpiryDate);
        Assert.Equal(DriverStatus.OnDuty, updated.Status);
        // Fields the request did not carry stay untouched (partial-update semantics).
        Assert.Equal("CDL-A", updated.LicenseClass);
        Assert.Equal(new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc), updated.LicenseIssuedDate);

        var untouched = await context.Drivers.AsNoTracking().FirstAsync(d => d.Id == second.Id);
        Assert.Equal("A-200", untouched.LicenseNumber);
        Assert.Equal(DriverStatus.Available, untouched.Status);
    }

    [Fact]
    public async Task UpdateDriver_rejects_a_license_number_taken_by_another_driver_in_the_organization()
    {
        await using var context = TestDb.NewContext();
        var first = SeedDriver(context, organizationId: 1, license: "A-100");
        SeedDriver(context, organizationId: 1, license: "A-200");

        var handler = new UpdateDriverCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var error = await Assert.ThrowsAsync<Atlas.Domain.Exceptions.DomainException>(() => handler.Handle(
            new UpdateDriverCommand(first.Id, LicenseNumber: "a-200"), CancellationToken.None));

        Assert.Equal("DUPLICATE_LICENSE_NUMBER", error.Code);
        Assert.Equal("A-100", (await context.Drivers.AsNoTracking().FirstAsync(d => d.Id == first.Id)).LicenseNumber);
    }

    [Fact]
    public async Task UpdateDriver_allows_a_driver_to_keep_its_own_license_number()
    {
        await using var context = TestDb.NewContext();
        var driver = SeedDriver(context, organizationId: 1, license: "A-100");

        var handler = new UpdateDriverCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        // Resending the unchanged value (a form submitting the whole record) is not a conflict.
        var result = await handler.Handle(
            new UpdateDriverCommand(driver.Id, LicenseNumber: "A-100"), CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public async Task UpdateDriver_rejects_a_caller_with_no_organization()
    {
        await using var context = TestDb.NewContext();
        var driver = SeedDriver(context, organizationId: 1, license: "A-100");

        var handler = new UpdateDriverCommandHandler(context, new FakeCurrentUserService(organizationId: null));

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(new UpdateDriverCommand(driver.Id, LicenseClass: "B"), CancellationToken.None));
        Assert.Equal("NO_ORGANIZATION", ex.Code);
    }

    [Fact]
    public async Task DeleteDriver_cannot_touch_another_tenants_driver()
    {
        await using var context = TestDb.NewContext();
        var otherOrgDriver = SeedDriver(context, organizationId: 2, license: "B-100");

        var handler = new DeleteDriverCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var ex = await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new DeleteDriverCommand(otherOrgDriver.Id), CancellationToken.None));
        Assert.Equal("Driver", ex.EntityName);

        Assert.False((await context.Drivers.AsNoTracking().FirstAsync(d => d.Id == otherOrgDriver.Id)).IsDeleted);
    }

    [Fact]
    public async Task DeleteDriver_soft_deletes_only_the_targeted_driver()
    {
        await using var context = TestDb.NewContext();
        var first = SeedDriver(context, organizationId: 1, license: "A-100");
        var second = SeedDriver(context, organizationId: 1, license: "A-200");

        var handler = new DeleteDriverCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        Assert.True(await handler.Handle(new DeleteDriverCommand(first.Id), CancellationToken.None));

        Assert.True((await context.Drivers.AsNoTracking().FirstAsync(d => d.Id == first.Id)).IsDeleted);
        Assert.False((await context.Drivers.AsNoTracking().FirstAsync(d => d.Id == second.Id)).IsDeleted);
    }

    [Fact]
    public async Task DeleteDriver_rejects_a_caller_with_no_organization()
    {
        await using var context = TestDb.NewContext();
        var driver = SeedDriver(context, organizationId: 1, license: "A-100");

        var handler = new DeleteDriverCommandHandler(context, new FakeCurrentUserService(organizationId: null));

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(new DeleteDriverCommand(driver.Id), CancellationToken.None));
        Assert.Equal("NO_ORGANIZATION", ex.Code);
    }

    [Fact]
    public async Task CreateDriver_persists_the_contact_details_it_asks_for()
    {
        await using var context = TestDb.NewContext();
        var handler = new CreateDriverCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        var id = await handler.Handle(new CreateDriverCommand(
            "  Ada ", " Lovelace ", "ADA@EXAMPLE.COM", "+15550100",
            "A-100", "CDL-A",
            new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(1990, 5, 5, 0, 0, 0, DateTimeKind.Utc)), CancellationToken.None);

        var driver = await context.Drivers.AsNoTracking().SingleAsync(d => d.Id == id);

        // The form demands a name and an email; they have to end up in a column, not in the
        // void — which is exactly what happened before these properties existed.
        Assert.Equal("Ada", driver.FirstName);
        Assert.Equal("Lovelace", driver.LastName);
        Assert.Equal("ADA@EXAMPLE.COM", driver.Email);
        Assert.Equal("+15550100", driver.Phone);
        Assert.Equal("Ada Lovelace", driver.FullName);
    }

    [Fact]
    public async Task UpdateDriver_updates_contact_details_and_clears_an_emptied_phone()
    {
        await using var context = TestDb.NewContext();
        var driver = SeedDriver(context, organizationId: 1, license: "A-100");

        var handler = new UpdateDriverCommandHandler(context, new FakeCurrentUserService(organizationId: 1));

        await handler.Handle(new UpdateDriverCommand(
            driver.Id, FirstName: "Grace", LastName: "Hopper", Email: "grace@example.com", Phone: ""), CancellationToken.None);

        var stored = await context.Drivers.AsNoTracking().FirstAsync(d => d.Id == driver.Id);
        Assert.Equal("Grace", stored.FirstName);
        Assert.Equal("Hopper", stored.LastName);
        Assert.Equal("grace@example.com", stored.Email);
        Assert.Null(stored.Phone);
    }
}
