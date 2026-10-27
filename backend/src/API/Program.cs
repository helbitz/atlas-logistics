using Atlas.Application;
using Atlas.Infrastructure;
using Atlas.Infrastructure.Data;
using Atlas.API.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// Npgsql maps DateTime to `timestamp with time zone` by default, which rejects the
// date-only values (`"2026-03-01"`, Kind=Unspecified) the Angular date inputs post and
// turns those writes into 500s. Legacy behaviour stores every DateTime as a naive UTC
// `timestamp without time zone` — safe here because the codebase writes DateTime.UtcNow
// everywhere (no DateTime.Now anywhere in src). Kept in sync with DesignTimeDbContextFactory
// so generated migrations match the runtime mapping.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Use ASPNETCORE_URLS env var or default to 5100 (avoids Hermes Studio port 8748 and common 5000 conflict)
var url = Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "http://localhost:5100";
builder.WebHost.UseUrls(url);

// Services
// JsonStringEnumConverter lets clients send enum members by name ("InTransit") or by number.
// Without it every enum-typed request body 400s on a string payload.
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddHttpContextAccessor();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Atlas API", Version = "v1" });
});

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// Register middleware as transient (required for UseMiddleware<T>)
builder.Services.AddTransient<ExceptionHandlingMiddleware>();

// Identity & Auth
builder.Services.AddIdentityCore<Atlas.Domain.Entities.Identity.ApplicationUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
})
.AddRoles<Atlas.Domain.Entities.Identity.ApplicationRole>()
.AddEntityFrameworkStores<Atlas.Infrastructure.Data.ApplicationDbContext>();

// --- Secrets -----------------------------------------------------------------------
// Resolve and validate secrets BEFORE anything consumes them. The committed
// appsettings.json carries no real JWT key or DB password: they must arrive via
// environment variables (Jwt__Key, ConnectionStrings__DefaultConnection) or user-secrets,
// and Production fails fast rather than booting on a placeholder.
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey))
{
    if (builder.Environment.IsProduction())
        throw new InvalidOperationException(
            "JWT:Key is not configured. Set the 'Jwt__Key' environment variable (or user-secret) before running in Production.");

    jwtKey = "DEV-INSECURE-KEY-ONLY-FOR-LOCAL-Atlas-Secret-Key-Change-In-Production";
    Console.WriteLine("WARNING: Jwt:Key not set; using an insecure DEV-only key. Do NOT use in Production.");
}
if (System.Text.Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("JWT:Key must be at least 32 bytes long (HMAC-SHA256).");

builder.Configuration["Jwt:Key"] = jwtKey;

var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(defaultConnection) || defaultConnection.Contains("CHANGEME"))
{
    if (builder.Environment.IsProduction())
        throw new InvalidOperationException(
            "ConnectionStrings:DefaultConnection is not configured. Set the 'ConnectionStrings__DefaultConnection' " +
            "environment variable (or user-secret) before running in Production.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            // Access tokens are short-lived now; the default 5-minute skew would
            // silently extend every one of them.
            ClockSkew = TimeSpan.FromSeconds(30),
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };

        // SignalR browsers cannot set an Authorization header on the WebSocket handshake,
        // so the hub client sends ?access_token=... ; without this the hub 401s.
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(accessToken) &&
                    context.HttpContext.Request.Path.StartsWithSegments("/tracking-hub"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    foreach (var role in Enum.GetNames(typeof(Atlas.Domain.Enums.UserRole)))
        options.AddPolicy(role, policy => policy.RequireRole(role));

    // Deny by default. Endpoints opt out explicitly with [AllowAnonymous].
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Throttle credential endpoints (login / register / refresh) per source address.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext =>
        System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

// CORS - explicit origin allow-list. Wildcard origins are never emitted, in any environment.
// Configure with Cors__AllowedOrigins__0=http://localhost:4200 (array form) or
// Cors__AllowedOrigins="http://localhost:4200;https://app.example.com" (semicolon form).
var configuredOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?.Where(o => !string.IsNullOrWhiteSpace(o)).ToArray();
if (configuredOrigins is not { Length: > 0 })
{
    var single = builder.Configuration["Cors:AllowedOrigins"];
    configuredOrigins = string.IsNullOrWhiteSpace(single)
        ? null
        : single.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
if (configuredOrigins is not { Length: > 0 })
{
    if (builder.Environment.IsProduction())
        throw new InvalidOperationException(
            "Cors:AllowedOrigins is not configured. Set 'Cors__AllowedOrigins__0' (and friends) to the SPA origin(s) before running in Production.");

    configuredOrigins = ["http://localhost:4200", "http://127.0.0.1:4200"];
    Console.WriteLine("WARNING: Cors:AllowedOrigins not set; allowing the local Angular dev server only.");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins(configuredOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .WithExposedHeaders("WWW-Authenticate")
              .AllowCredentials()); // required for SignalR's WebSockets/long-poll handshake
});

// SignalR
builder.Services.AddSignalR();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Apply schema migrations FIRST. Seeding before Migrate() meant every seed threw
// "no such table" on a fresh database and the failure was swallowed, leaving an
// empty database with no admin user.
try
{
    using (var scope = app.Services.CreateScope())
    {
        var migrateDb = scope.ServiceProvider.GetRequiredService<Atlas.Infrastructure.Data.ApplicationDbContext>();
        await migrateDb.Database.MigrateAsync(CancellationToken.None);
    }
    app.Logger.LogInformation("Database migrated successfully.");
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Database migration failed.");
    if (!app.Environment.IsDevelopment())
        throw; // never serve traffic against an un-migrated schema
}

// Seed roles/admin via Identity services. Runs after Migrate(); the roles are created
// before the admin user so the UserRoles FK resolves.
try
{
    using (var scope = app.Services.CreateScope())
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.RoleManager<Atlas.Domain.Entities.Identity.ApplicationRole>>();
        foreach (var roleName in Enum.GetNames(typeof(Atlas.Domain.Enums.UserRole)))
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new Atlas.Domain.Entities.Identity.ApplicationRole
                {
                    Name = roleName,
                    RoleType = (Atlas.Domain.Enums.UserRole)Enum.Parse(typeof(Atlas.Domain.Enums.UserRole), roleName),
                    IsSystemRole = true
                });
        }

        var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Atlas.Domain.Entities.Identity.ApplicationUser>>();

        // Seed the default organization (Id = 1) so that the admin user's OrganizationId
        // FK and Tenancy:DefaultOrganizationId resolve. Seeding lives in code, not in a
        // migration, so it is provider-neutral and idempotent.
        var dbContext = scope.ServiceProvider.GetRequiredService<Atlas.Infrastructure.Data.ApplicationDbContext>();
        var orgExists = await dbContext.Organizations.AnyAsync(o => o.Id == 1);
        if (!orgExists)
        {
            dbContext.Organizations.Add(new Atlas.Domain.Entities.Identity.ApplicationOrganization
            {
                Id = 1,
                Name = "Atlas Platform",
                LegalName = "Atlas Logistics Platform Inc.",
                StreetAddress = "100 Platform Lane",
                City = "Seattle",
                StateProvince = "WA",
                PostalCode = "98101",
                Country = "US",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });
            await dbContext.SaveChangesAsync();

            // Inserting an explicit key does not advance PostgreSQL's identity sequence,
            // so the next organization would be assigned Id 1 and violate the PK.
            await dbContext.Database.ExecuteSqlRawAsync(
                """
                SELECT setval(
                    pg_get_serial_sequence('"Organizations"', 'Id'),
                    (SELECT COALESCE(MAX("Id"), 1) FROM "Organizations"),
                    true);
                """);
        }

        // `??` alone is not enough: docker-compose expands an unset variable to an empty
        // string, which would otherwise become the admin's email address.
        var adminEmail = builder.Configuration["Seed:AdminEmail"];
        if (string.IsNullOrWhiteSpace(adminEmail)) adminEmail = "admin@atlas.com";
        var adminPassword = builder.Configuration["Seed:AdminPassword"];
        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin == null)
        {
            // Never create a known-credential PlatformOwner in Production. Provide
            // Seed__AdminPassword to opt in, otherwise seeding stops here.
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                if (!app.Environment.IsDevelopment())
                {
                    app.Logger.LogWarning(
                        "Admin user {Email} not seeded: Seed__AdminPassword is not configured. Create the first operator out of band.",
                        adminEmail);
                }
                else
                {
                    adminPassword = "Admin123!";
                    app.Logger.LogWarning("Development only: seeding {Email} with the well-known development password.", adminEmail);
                }
            }

            if (!string.IsNullOrWhiteSpace(adminPassword))
            {
                var adminUser = new Atlas.Domain.Entities.Identity.ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true,
                    IsActive = true,
                    OrganizationId = 1
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "PlatformOwner");
                else
                    app.Logger.LogError("Admin seed failed: {Errors}", string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        Console.WriteLine("Database identity initialized successfully.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Warning during identity seeding: {ex.Message}");
}

// Idempotent DEMO seed: make sure every warehouse has a populated inventory so the
// "View Inventory" feature shows meaningful data. Development only — never write
// fabricated stock into a real tenant's warehouse. Skips a warehouse that already
// has at least the baseline number of items.
try
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Skipped: demo inventory seeding is Development-only.");

    using var invScope = app.Services.CreateScope();
    var invDb = invScope.ServiceProvider.GetRequiredService<Atlas.Infrastructure.Data.ApplicationDbContext>();
    var allWarehouses = await invDb.Warehouses.AsNoTracking().ToListAsync();
    foreach (var wh in allWarehouses)
    {
        var existing = await invDb.InventoryItems.CountAsync(i => i.WarehouseId == wh.Id);
        if (existing >= 6) continue;

        var samples = new (string Sku, string Name, string Category, decimal Weight, int Qty, int Reorder, string Unit)[]
        {
            ("BOX-STD", "Cardboard Box 40x40x40", "Packaging", 0.6m, 250, 80, "Each"),
            ("WRAP-BUB", "Bubble Wrap Roll", "Packaging", 2.0m, 120, 40, "Roll"),
            ("PALLET-W", "Wooden Pallet 120x100", "Equipment", 25.0m, 90, 25, "Each"),
            ("TAPE-IND", "Industrial Strapping Tape", "Packaging", 0.3m, 200, 50, "Roll"),
            ("FOAM-PAD", "Foam Padding Sheet", "Packaging", 1.5m, 150, 40, "Each"),
            ("LABEL-SH", "Shipping Label Sheet", "Consumable", 0.1m, 500, 150, "Pack"),
            ("SCAN-HHD", "Handheld Scanner", "Equipment", 0.4m, 15, 5, "Each"),
            ("GLOVES-S", "Safety Gloves (pair)", "Safety", 0.1m, 300, 100, "Pair"),
        };

        foreach (var s in samples)
        {
            invDb.InventoryItems.Add(new Atlas.Domain.Entities.Warehouse.InventoryItem
            {
                Sku = $"{s.Sku}-{wh.Code}",
                Name = s.Name,
                Description = $"{s.Name} stocked at {wh.Name}",
                Category = s.Category,
                WeightKg = s.Weight,
                QuantityOnHand = s.Qty,
                ReorderLevel = s.Reorder,
                UnitOfMeasure = s.Unit,
                WarehouseId = wh.Id,
                CreatedAt = DateTime.UtcNow,
            });
        }
        await invDb.SaveChangesAsync();
    }
    Console.WriteLine("Warehouse inventory seed ensured.");
}
catch (Exception ex)
{
    Console.WriteLine($"Warning during inventory seed: {ex.Message}");
}


// Pipeline
// The exception handler runs first so it can catch everything registered below it.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Serve the Angular SPA from wwwroot *only when it has been copied there*
// (see scripts/copy-spa.sh / copy-spa.bat). In production the SPA is served by
// the nginx container (docker-compose.prod.yml); in dev by `ng serve` + proxy.
// Guarding on File.Exists keeps this mode opt-in and avoids a 404 fallback when
// wwwroot/index.html is absent.
app.UseStaticFiles();
var spaIndex = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "index.html");
if (File.Exists(spaIndex))
{
    // AllowAnonymous is required: the authorization FallbackPolicy would otherwise 401 the SPA shell.
    app.MapFallbackToFile("index.html").AllowAnonymous();
}

app.MapHealthChecks("/health").AllowAnonymous();

app.UseCors("AllowFrontend");
app.UseRateLimiter();
app.UseAuthentication();
// Audit logging sits after authentication so the acting user is known.
app.UseMiddleware<AuditLogMiddleware>();
app.UseAuthorization();
app.MapControllers();
app.MapHub<Atlas.API.Hubs.TrackingHub>("/tracking-hub").RequireAuthorization();

Console.WriteLine($"Atlas API starting on {url}");
await app.RunAsync();
