using System.Security.Claims;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Identity;

namespace Atlas.API.Middleware;

/// <summary>
/// Writes an <see cref="AuditLog"/> entry for every mutating HTTP request
/// (POST / PUT / PATCH / DELETE) after the response has been produced.
///
/// Notes:
/// * Runs <em>after</em> authentication so <c>ClaimTypes.NameIdentifier</c> is populated
///   (the token emits <c>nameid</c>, not <c>sub</c> — reading "sub" recorded null for
///   every request).
/// * The audit row is written in its own dependency-injection scope so it can never flush
///   unsaved changes left in the request's DbContext by a failed handler.
/// * Auth endpoints are excluded: they are unauthenticated, high-volume, and auditing them
///   gives anyone a cheap way to flood the audit table.
/// </summary>
public class AuditLogMiddleware
{
    private static readonly string[] ExcludedPathPrefixes =
    [
        "/api/auth",   // login / register / refresh / logout — audited by the handlers themselves if ever needed
        "/api/health",
        "/tracking-hub",
    ];

    private readonly RequestDelegate _next;

    public AuditLogMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(
        HttpContext context,
        IServiceScopeFactory scopeFactory,
        ILogger<AuditLogMiddleware> logger)
    {
        var method = context.Request.Method;
        var isMutating =
            HttpMethods.IsPost(method) || HttpMethods.IsPut(method) ||
            HttpMethods.IsPatch(method) || HttpMethods.IsDelete(method);

        if (!isMutating || IsExcluded(context.Request.Path.Value))
        {
            await _next(context);
            return;
        }

        // Capture identity before the response completes; the principal is set by
        // UseAuthentication, which runs before this middleware.
        var userIdValue =
            context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? context.User?.FindFirst("sub")?.Value;
        var userAgent = context.Request.Headers.UserAgent.ToString();
        var ipAddress = context.Connection.RemoteIpAddress?.ToString();
        var path = context.Request.Path.Value;
        var timestamp = DateTime.UtcNow;

        try
        {
            await _next(context);
        }
        finally
        {
            try
            {
                var entry = new AuditLog
                {
                    UserId = long.TryParse(userIdValue, out var uid) ? uid : null,
                    Action = $"{method} {path}",
                    EntityType = "HttpEndpoint",
                    EntityId = null,
                    OldValues = null,
                    NewValues = $"Status={context.Response.StatusCode}",
                    IpAddress = ipAddress,
                    UserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : userAgent,
                    CreatedAt = timestamp,
                    CreatedBy = userIdValue,
                };

                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
                db.AuditLogs.Add(entry);
                await db.SaveChangesAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                // Audit failures must never turn a successful request into a 500.
                logger.LogWarning(ex, "Failed to write audit log entry for {Method} {Path}", method, path);
            }
        }
    }

    private static bool IsExcluded(string? path) =>
        path is not null && ExcludedPathPrefixes.Any(p =>
            path.StartsWith(p, StringComparison.OrdinalIgnoreCase));
}
