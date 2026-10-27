using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Atlas.Infrastructure.Data;

namespace Atlas.Infrastructure;

/// <summary>
/// Design-time factory for <c>dotnet ef</c>. PostgreSQL is the only supported provider —
/// see ASSESSMENT.md §9 — so migrations are always generated for Npgsql.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // Keep design-time column types identical to runtime (see Program.cs): DateTime
        // maps to `timestamp without time zone` holding UTC values.
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings:DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=atlas;Username=postgres;Password=postgres";

        if (connectionString.StartsWith("Data Source", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "PostgreSQL is the only supported EF Core provider. Set ConnectionStrings__DefaultConnection " +
                "to a Postgres connection string (`docker compose up -d postgres` starts one).");

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString);

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
