using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Atlas.Infrastructure.Data;
using Atlas.Infrastructure.Services;
using Atlas.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the data access stack. PostgreSQL is the only supported provider
    /// (ASSESSMENT.md §9 records the decision); an explicit <c>Database:Provider</c> of
    /// anything else is a configuration error rather than a silent fallback.
    /// </summary>
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        var providerSetting = configuration["Database:Provider"];
        if (!string.IsNullOrWhiteSpace(providerSetting)
            && !string.Equals(providerSetting, "Postgres", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(providerSetting, "Npgsql", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Database:Provider is '{providerSetting}' but only 'Postgres' is supported. " +
                "Remove the setting or set it to 'Postgres'.");
        }

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("CHANGEME"))
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is not configured. Start the database with " +
                "`docker compose up -d postgres` and set it, e.g. " +
                "Host=localhost;Port=5432;Database=atlas;Username=postgres;Password=postgres");

        if (connectionString.StartsWith("Data Source", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection looks like a SQLite connection string; " +
                "PostgreSQL is the only supported provider.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                // Retry only connection failures, not transactions: a retried transaction
                // would replay side effects that EF cannot roll back safely.
                npgsql.EnableRetryOnFailure(maxRetryCount: 3)));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // Tenant identity for every handler. Never trust an OrganizationId that arrives in a
        // request body — this is the only accepted source.
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
