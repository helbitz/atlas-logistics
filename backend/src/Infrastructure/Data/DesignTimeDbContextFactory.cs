using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Atlas.Infrastructure.Data;

namespace Atlas.Infrastructure;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=atlas;Username=postgres;Password=postgres";

        // Design-time factory supports both PostgreSQL (primary) and SQLite (local dev).
        // When the connection string starts with "Data Source=" we use SQLite so that
        // local dev machines without PostgreSQL can still run migrations.
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        if (connectionString.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
        {
            optionsBuilder.UseSqlite(connectionString);
        }
        else
        {
            optionsBuilder.UseNpgsql(connectionString);
        }
        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
