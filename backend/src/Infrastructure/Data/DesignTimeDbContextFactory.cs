using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Atlas.Infrastructure.Data;

namespace Atlas.Infrastructure;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // Design-time (dotnet ef migrations) must target PostgreSQL to stay consistent
        // with the committed migrations and the model snapshot.
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=atlas;Username=postgres;Password=postgres");
        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
