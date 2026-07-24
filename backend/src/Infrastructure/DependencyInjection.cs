using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Atlas.Infrastructure.Data;
using Atlas.Infrastructure.Services;
using Atlas.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=atlas.db";

        // Auto-detect provider from connection string format:
        //   "Data Source=..."  -> SQLite (local dev)
        //   anything else      -> PostgreSQL (primary)
        // Migrations are PostgreSQL-flavored; for SQLite dev, add a separate SQLite migration set.
        if (connectionString.StartsWith("Data Source="))
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connectionString));
        }
        else
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString));
        }

        services.AddScoped<IApplicationDbContext>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}
