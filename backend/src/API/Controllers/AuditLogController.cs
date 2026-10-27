using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "PlatformOwner,OrganizationOwner,FleetManager")]
public class AuditLogController(IApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAuditLogs([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        var (page, size) = Pagination.Clamp(pageNumber, pageSize);

        var query = ((IQueryable<AuditLog>)context.AuditLogs)
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt);

        var totalCount = await query.LongCountAsync();
        var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)size);

        return Ok(new
        {
            success = true,
            data = new
            {
                items = items.Select(a => new
                {
                    a.Id,
                    a.UserId,
                    a.Action,
                    a.EntityType,
                    a.EntityId,
                    a.OldValues,
                    a.NewValues,
                    a.CreatedAt,
                    a.CreatedBy,
                    a.UpdatedBy,
                    a.UpdatedAt
                }).ToList(),
                totalCount,
                pageNumber = page,
                pageSize = size,
                totalPages,
                hasPrevious = page > 1,
                hasNext = page < totalPages
            }
        });
    }
}
