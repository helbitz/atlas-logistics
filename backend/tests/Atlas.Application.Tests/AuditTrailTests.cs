using Atlas.Domain.Entities.Common;
using Atlas.Domain.Entities.Fleet;
using Xunit;

namespace Atlas.Application.Tests;

/// <summary>
/// Business keys reach paperwork, so they must be unique under concurrency — the old
/// `new Random().Next(10000, 99999)` generator collided both across clock ticks (time-seeded
/// Random) and simply by exhausting 90k values per day.
/// </summary>
public class BusinessKeyTests
{
    [Fact]
    public void Create_follows_the_prefix_date_suffix_shape()
    {
        var key = BusinessKey.Create("DLV");

        var parts = key.Split('-');
        Assert.Equal(3, parts.Length);
        Assert.Equal("DLV", parts[0]);
        Assert.Equal(DateTime.UtcNow.ToString("yyyyMMdd"), parts[1]);
        Assert.Equal(6, parts[2].Length);
        Assert.Matches("^[0-9A-HJ-NP-TV-Z]+$", parts[2]);
    }

    [Fact]
    public void Create_fills_the_keyspace()
    {
        // 1,000 draws from a ~10^9 keyspace have an expected 0.0005 collisions, so distinct
        // output is a real requirement. The old `new Random()` generator, seeded from the
        // clock, returned the *same* value for every call within one tick — this fails hard.
        const int draws = 1_000;
        var keys = new HashSet<string>();

        for (var i = 0; i < draws; i++)
            keys.Add(BusinessKey.Create("WO"));

        Assert.True(keys.Count >= draws * 0.99,
            $"Only {keys.Count} of {draws} generated keys were distinct.");
    }

    [Fact]
    public void Create_keeps_prefixes_independent()
    {
        Assert.StartsWith("WO-", BusinessKey.Create("WO"));
        Assert.StartsWith("DRV-", BusinessKey.Create("DRV"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_a_missing_prefix(string prefix)
    {
        Assert.Throws<ArgumentException>(() => BusinessKey.Create(prefix));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(17)]
    public void Create_rejects_out_of_range_lengths(int length)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BusinessKey.Create("DLV", length));
    }
}

/// <summary>
/// CreatedAt/UpdatedAt/DeletedAt/CreatedBy used to be set by whichever handler remembered
/// to, so most rows carried nulls. The context stamps them for every entity now.
/// </summary>
public class AuditTrailTests
{
    private static Vehicle NewVehicle() => new()
    {
        OrganizationId = 1,
        LicensePlate = "PLATE-1",
        Vin = "VIN-1",
    };

    [Fact]
    public async Task Insert_stamps_created_at_and_the_author()
    {
        using var ctx = TestDb.NewApplicationContext(new FakeCurrentUserService(userId: 42));
        var vehicle = NewVehicle();

        ctx.Vehicles.Add(vehicle);
        await ctx.SaveChangesAsync();

        Assert.True(vehicle.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
        Assert.Equal("42", vehicle.CreatedBy);
        Assert.Null(vehicle.UpdatedAt);
    }

    [Fact]
    public async Task Insert_keeps_an_explicit_CreatedAt()
    {
        using var ctx = TestDb.NewApplicationContext();
        var createdAt = new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var vehicle = NewVehicle();

        vehicle.CreatedAt = createdAt;
        ctx.Vehicles.Add(vehicle);
        await ctx.SaveChangesAsync();

        Assert.Equal(createdAt, vehicle.CreatedAt);
    }

    [Fact]
    public async Task Update_stamps_updated_at_and_the_author()
    {
        var database = TestDb.NewDatabaseName();
        using (var seed = TestDb.NewApplicationContext(database))
        {
            seed.Vehicles.Add(NewVehicle());
            await seed.SaveChangesAsync();
        }

        using var ctx = TestDb.NewApplicationContext(database, new FakeCurrentUserService(userId: 7));
        var vehicle = ctx.Vehicles.Single();

        vehicle.LicensePlate = "PLATE-2";
        await ctx.SaveChangesAsync();

        Assert.NotNull(vehicle.UpdatedAt);
        Assert.Equal("7", vehicle.UpdatedBy);
    }

    [Fact]
    public async Task Soft_delete_stamps_deleted_at_once()
    {
        var database = TestDb.NewDatabaseName();
        using (var seed = TestDb.NewApplicationContext(database))
        {
            seed.Vehicles.Add(NewVehicle());
            await seed.SaveChangesAsync();
        }

        using var ctx = TestDb.NewApplicationContext(database, new FakeCurrentUserService(userId: 7));
        var vehicle = ctx.Vehicles.Single();

        vehicle.IsDeleted = true;
        await ctx.SaveChangesAsync();
        var firstDeletion = vehicle.DeletedAt;
        Assert.NotNull(firstDeletion);

        // A later edit of the archived row must not move the deletion timestamp.
        vehicle.LicensePlate = "PLATE-3";
        await ctx.SaveChangesAsync();

        Assert.Equal(firstDeletion, vehicle.DeletedAt);
    }

    [Fact]
    public async Task Writes_without_a_caller_are_attributed_to_the_system()
    {
        using var ctx = TestDb.NewApplicationContext(new FakeCurrentUserService(userId: null));
        var vehicle = NewVehicle();

        ctx.Vehicles.Add(vehicle);
        await ctx.SaveChangesAsync();

        Assert.Equal("system", vehicle.CreatedBy);
    }
}
