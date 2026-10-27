using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Infrastructure.Data;

namespace Atlas.Application.Tests;

/// <summary>
/// Stand-in for the JWT-backed <see cref="ICurrentUserService"/>. Handlers take their
/// organization from here — never from the request body — so every test states the
/// caller's tenant explicitly.
/// </summary>
public class FakeCurrentUserService : ICurrentUserService
{
    public FakeCurrentUserService(long? organizationId = 1, long? userId = 1, params string[] roles)
    {
        OrganizationId = organizationId;
        UserId = userId;
        Roles = roles;
    }

    public long? OrganizationId { get; }
    public long? UserId { get; }
    public bool IsAuthenticated => OrganizationId.HasValue;
    public IReadOnlyCollection<string> Roles { get; }
    public bool IsInRole(string role) => Roles.Contains(role);
}

public static class TestDb
{
    /// <summary>Fresh InMemory database per call so tests never share state.</summary>
    public static TestDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var ctx = new TestDbContext(options);
        ctx.Database.EnsureCreated();
        return ctx;
    }

    /// <summary>
    /// The real <see cref="ApplicationDbContext"/> on InMemory, for behaviour that lives in
    /// it rather than in handlers (audit stamping). Relational-only annotations (filtered
    /// indexes, xmin) are ignored by the InMemory provider.
    /// </summary>
    public static ApplicationDbContext NewApplicationContext(Atlas.Application.Interfaces.ICurrentUserService? currentUser = null)
        => NewApplicationContext(NewDatabaseName(), currentUser);

    /// <summary>Same database name in → same database out; used to seed in one context and assert in another.</summary>
    public static ApplicationDbContext NewApplicationContext(string databaseName, Atlas.Application.Interfaces.ICurrentUserService? currentUser = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: databaseName)
            .Options;
        var ctx = new ApplicationDbContext(options, currentUser);
        ctx.Database.EnsureCreated();
        return ctx;
    }

    public static string NewDatabaseName() => Guid.NewGuid().ToString();
}
