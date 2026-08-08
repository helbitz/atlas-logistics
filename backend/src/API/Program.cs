using Atlas.Application;
using Atlas.Infrastructure;
using Atlas.Infrastructure.Data;
using Atlas.API.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Use ASPNETCORE_URLS env var or default to 5100 (avoids Hermes Studio port 8748 and common 5000 conflict)
var url = Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? "http://localhost:5100";
builder.WebHost.UseUrls(url);

// Services
builder.Services.AddControllers();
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
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization(options =>
{
    foreach (var role in Enum.GetNames(typeof(Atlas.Domain.Enums.UserRole)))
        options.AddPolicy(role, policy => policy.RequireRole(role));
});

// Secret/environment validation. The committed appsettings.json no longer contains a
// real JWT key or DB password; they MUST be supplied via environment variables
// (Jwt__Key, ConnectionStrings__DefaultConnection) or user-secrets. Fail fast in
// Production so a default/placeholder secret can never ship.
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey))
{
    if (builder.Environment.IsProduction())
        throw new InvalidOperationException(
            "JWT:Key is not configured. Set the 'Jwt__Key' environment variable (or user-secret) before running in Production.");

    jwtKey = "DEV-INSECURE-KEY-ONLY-FOR-LOCAL-Atlas-Secret-Key-Change-In-Production";
    Console.WriteLine("WARNING: Jwt:Key not set; using an insecure DEV-only key. Do NOT use in Production.");
}
if (jwtKey.Length < 32)
    throw new InvalidOperationException("JWT:Key must be at least 32 characters long.");

builder.Configuration["Jwt:Key"] = jwtKey;

var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(defaultConnection) || defaultConnection.Contains("CHANGEME"))
{
    if (builder.Environment.IsProduction())
        throw new InvalidOperationException(
            "ConnectionStrings:DefaultConnection is not configured. Set the 'ConnectionStrings__DefaultConnection' " +
            "environment variable (or user-secret) before running in Production.");
}

// CORS - allow all origins for development (no credentials needed, JWT is in headers)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Seed roles/admin via Identity services first so second migrations that
// rely on `RoleId` FK values can use them consistently.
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

        // Seed the default organization (Id = 1) so that the admin user's
        // OrganizationId FK resolves. The original migration used InsertData for this
        // on PostgreSQL; for SQLite dev we seed it here in code.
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
        }

        var adminEmail = "admin@atlas.com";
        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin == null)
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

            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(adminUser, "PlatformOwner");

            Console.WriteLine("Admin user seeded successfully.");
        }

        Console.WriteLine("Database identity initialized successfully.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Warning during identity seeding: {ex.Message}");
}

// Idempotent dev seed: make sure every warehouse has a populated inventory so the
// "View Inventory" feature shows meaningful data. Skips insertion when a warehouse
// already has at least the baseline number of items.
try
{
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

// Apply EF Core migrations after identity is seeded so FK-backed inserts are stable.
try
{
    using (var scope = app.Services.CreateScope())
    {
        var migrateDb = scope.ServiceProvider.GetRequiredService<Atlas.Infrastructure.Data.ApplicationDbContext>();
        migrateDb.Database.Migrate();
    }
    Console.WriteLine("Database migrated successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"Warning during migration: {ex.Message}");
}

// SQLite-specific dev fix: if the AspNetUsers.OrganizationId column was created as
// NOT NULL before the domain model was changed to nullable, relax it here so user
// creation/registration does not fail with FK errors on local development.
try
{
    using var sqlScope = app.Services.CreateScope();
    var sqlDb = sqlScope.ServiceProvider.GetRequiredService<Atlas.Infrastructure.Data.ApplicationDbContext>();
    if (sqlDb.Database.IsRelational() && sqlDb.Database.ProviderName?.Contains("Sqlite") == true)
    {
        var sql = """
            PRAGMA foreign_keys = OFF;
            CREATE TABLE IF NOT EXISTS __AspNetUsersTmp (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                FirstName TEXT NOT NULL,
                LastName TEXT NOT NULL,
                IsActive INTEGER NOT NULL,
                LastLoginAt TEXT NULL,
                ProfilePictureUrl TEXT NULL,
                PhoneNumberVerified TEXT NULL,
                PreferredLanguage TEXT NULL,
                TimeZone TEXT NULL,
                RefreshToken TEXT NULL,
                RefreshTokenExpiry TEXT NULL,
                OrganizationId INTEGER NULL,
                UserName TEXT NULL,
                NormalizedUserName TEXT NULL,
                Email TEXT NULL,
                NormalizedEmail TEXT NULL,
                EmailConfirmed INTEGER NOT NULL,
                PasswordHash TEXT NULL,
                SecurityStamp TEXT NULL,
                ConcurrencyStamp TEXT NULL,
                PhoneNumber TEXT NULL,
                PhoneNumberConfirmed INTEGER NOT NULL,
                TwoFactorEnabled INTEGER NOT NULL,
                LockoutEnd TEXT NULL,
                LockoutEnabled INTEGER NOT NULL,
                AccessFailedCount INTEGER NOT NULL
            );
            INSERT INTO __AspNetUsersTmp SELECT Id, FirstName, LastName, IsActive, LastLoginAt, ProfilePictureUrl, PhoneNumberVerified, PreferredLanguage, TimeZone, RefreshToken, RefreshTokenExpiry, OrganizationId, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount FROM AspNetUsers;
            DROP TABLE AspNetUsers;
            ALTER TABLE __AspNetUsersTmp RENAME TO AspNetUsers;
            CREATE INDEX IF NOT EXISTS EmailIndex ON AspNetUsers (NormalizedEmail);
            CREATE UNIQUE INDEX IF NOT EXISTS UserNameIndex ON AspNetUsers (NormalizedUserName);
            CREATE INDEX IF NOT EXISTS IX_AspNetUsers_OrganizationId ON AspNetUsers (OrganizationId);
            PRAGMA foreign_keys = ON;
            """;
        sqlDb.Database.ExecuteSqlRaw(sql);
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Warning during sqlite dev schema fix: {ex.Message}");
}

// Pipeline
// Serve the Angular SPA from wwwroot *only when it has been copied there*
// (see scripts/copy-spa.sh / copy-spa.bat). In production the SPA is served by
// the nginx container (docker-compose.prod.yml); in dev by `ng serve` + proxy.
// Guarding on File.Exists keeps this mode opt-in and avoids a 404 fallback when
// wwwroot/index.html is absent.
app.UseStaticFiles();
var spaIndex = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "index.html");
if (File.Exists(spaIndex))
{
    app.MapFallbackToFile("index.html");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<AuditLogMiddleware>();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<Atlas.API.Hubs.TrackingHub>("/tracking-hub").RequireAuthorization();

Console.WriteLine($"Atlas API starting on {url}");
await app.RunAsync();
