using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuditLogController(ISender mediator, IApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAuditLogs([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
    {
        var query = ((IQueryable<AuditLog>)context.AuditLogs)
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        var items = await query.ToListAsync();
        var totalCount = await ((IQueryable<AuditLog>)context.AuditLogs).AsNoTracking().LongCountAsync();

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
                pageNumber,
                pageSize,
                totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                hasPrevious = pageNumber > 1,
                hasNext = pageNumber < (int)Math.Ceiling(totalCount / (double)pageSize)
            }
        });
    }
}
