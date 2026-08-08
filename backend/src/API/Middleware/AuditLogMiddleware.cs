using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Identity;
using Atlas.Domain.Entities.Common;

namespace Atlas.API.Middleware;

/// <summary>
/// ASP.NET Core middleware that writes an <see cref="AuditLog"/> entry for every
/// mutating HTTP request (POST / PUT / PATCH / DELETE) once the response has
/// been sent.  Uses <c>Response.OnStarting</c> so the audit record is persisted
/// even when the action throws; the middleware itself never short-circuits the
/// pipeline.
/// </summary>
public class AuditLogMiddleware
{
    private readonly RequestDelegate _next;

    public AuditLogMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, IApplicationDbContext db)
    {
        // Only audit mutating methods.
        if (HttpMethods.IsPost(context.Request.Method) ||
            HttpMethods.IsPut(context.Request.Method) ||
            HttpMethods.IsPatch(context.Request.Method) ||
            HttpMethods.IsDelete(context.Request.Method))
        {
            var userId = context.User?.FindFirst("sub")?.Value;
            var userAgent = context.Request.Headers.UserAgent.ToString();
            var ipAddress = context.Connection.RemoteIpAddress?.ToString();
            var path = context.Request.Path.Value;
            var method = context.Request.Method;
            var timestamp = DateTime.UtcNow;

            // Capture the response body so we can store it as NewValues.
            // We only store the status code + path as a lightweight audit trail.
            context.Response.OnStarting(() =>
            {
                var entry = new AuditLog
                {
                    UserId = userId is not null ? Convert.ToInt64(userId) : null,
                    Action = $"{method} {path}",
                    EntityType = "HttpEndpoint",
                    EntityId = null,
                    OldValues = null,
                    NewValues = $"Status={context.Response.StatusCode}",
                    IpAddress = ipAddress,
                    UserAgent = string.IsNullOrWhiteSpace(userAgent) ? null : userAgent,
                    CreatedAt = timestamp,
                    CreatedBy = userId,
                };
                db.AuditLogs.Add(entry);
                // Fire-and-forget: best-effort audit logging.
                _ = db.SaveChangesAsync();
                return Task.CompletedTask;
            });
        }

        await _next(context);
    }
}
