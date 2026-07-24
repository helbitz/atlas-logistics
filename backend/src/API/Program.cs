using Atlas.Application;
using Atlas.Infrastructure;
using Atlas.API.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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

// Seed data on startup using UserManager (handles password hashing correctly)
try
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<Atlas.Infrastructure.Data.ApplicationDbContext>();
        // Apply pending EF migrations (does NOT create schema from the model, unlike EnsureCreated).
        // Works for PostgreSQL (primary) and SQLite (local dev). Seeds are handled by migrations.
        db.Database.Migrate();

        var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<Atlas.Domain.Entities.Identity.ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.RoleManager<Atlas.Domain.Entities.Identity.ApplicationRole>>();

        // Seed roles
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

        // Seed admin user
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

        // Default organization (Id = 1) is created by the InitialCreate migration (InsertData).
        // No manual insert here to avoid conflicting with the migration seed.

        Console.WriteLine("Database initialized successfully.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Warning during seeding: {ex.Message}");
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
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<Atlas.API.Hubs.TrackingHub>("/tracking-hub").RequireAuthorization();

Console.WriteLine($"Atlas API starting on {url}");
await app.RunAsync();
