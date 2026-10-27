using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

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
}
