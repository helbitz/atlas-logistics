using System.Net;
using System.Text.Json;

namespace Atlas.API.Middleware;

public class ExceptionHandlingMiddleware : IMiddleware
{
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger) => _logger = logger;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Atlas.Domain.Exceptions.NotFoundException ex)
        {
            _logger.LogWarning(ex, "Not found: {Message}", ex.Message);
            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            await WriteErrorAsync(context, "NOT_FOUND", ex.Message);
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException ex)
        {
            // The row changed between read and write (xmin concurrency token). Tell the
            // client to reload instead of pretending the write applied.
            _logger.LogWarning(ex, "Concurrency conflict: {Message}", ex.Message);
            context.Response.StatusCode = (int)HttpStatusCode.Conflict;
            await WriteErrorAsync(context, "CONCURRENCY_CONFLICT",
                "This record was changed by someone else. Reload it and try again.");
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            // A unique index (license plate, VIN, customer email, tracking number, …) caught a
            // duplicate. Getting that far means two requests raced past the handler's own check,
            // so it is a conflict for the client — not an unhandled server error.
            _logger.LogWarning(ex, "Unique constraint violation: {Message}", ex.Message);
            context.Response.StatusCode = (int)HttpStatusCode.Conflict;
            await WriteErrorAsync(context, "DUPLICATE_KEY",
                "Another record already uses this value.");
        }
        catch (Atlas.Domain.Exceptions.DomainException ex)
            when (ex.Code is "NO_ORGANIZATION" or "NO_USER")
        {
            // The token authenticated but carries no tenant (or no identity), so the request
            // cannot be scoped. That is an authentication problem, not a bad request.
            _logger.LogWarning(ex, "Request without organization context: {Message}", ex.Message);
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await WriteErrorAsync(context, ex.Code, ex.Message, ex.Errors);
        }
        catch (Atlas.Domain.Exceptions.DomainException ex)
        {
            _logger.LogError(ex, "Domain error: {Code} - {Message}", ex.Code, ex.Message);
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await WriteErrorAsync(context, ex.Code, ex.Message, ex.Errors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await WriteErrorAsync(context, "INTERNAL_ERROR", "An unexpected error occurred.");
        }
    }

    /// <summary>
    /// PostgreSQL sqlstate 23505 (unique_violation) as reported by the provider exception EF
    /// Core wraps. Read from <see cref="System.Data.Common.DbException.SqlState"/> so the API
    /// does not need a compile-time reference to Npgsql.
    /// </summary>
    private static bool IsUniqueViolation(Microsoft.EntityFrameworkCore.DbUpdateException ex)
        => ex.InnerException is System.Data.Common.DbException db && db.SqlState == "23505";

    private static async Task WriteErrorAsync(HttpContext context, string code, string message, Dictionary<string, string[]>? errors = null)
    {
        context.Response.ContentType = "application/json";
        var response = new
        {
            success = false,
            error = new { code, message },
            validationErrors = errors
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
