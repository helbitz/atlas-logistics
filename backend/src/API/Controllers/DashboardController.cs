using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Dashboard.Queries.GetDashboardStats;
using Atlas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController(ISender mediator, ApplicationDbContext context) : ControllerBase
{
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = await mediator.Send(new GetDashboardStatsQuery());
        return Ok(new { success = true, data = stats });
    }

    [HttpGet("fleet-summary")]
    public async Task<IActionResult> GetFleetSummary()
    {
        var vehicles = await context.Vehicles.AsNoTracking().ToListAsync();
        
        var summary = new
        {
            totalVehicles = vehicles.Count,
            byStatus = Enum.GetValues<Atlas.Domain.Enums.VehicleStatus>().Select(status => new
            {
                status = status.ToString(),
                count = vehicles.Count(v => v.Status == status)
            }).ToList(),
            byType = Enum.GetValues<Atlas.Domain.Enums.VehicleType>().Select(type => new
            {
                type = type.ToString(),
                count = vehicles.Count(v => v.Type == type)
            }).ToList()
        };

        return Ok(new { success = true, data = summary });
    }

    [HttpGet("delivery-trends")]
    public async Task<IActionResult> GetDeliveryTrends([FromQuery] int days = 30)
    {
        var startDate = DateTime.UtcNow.AddDays(-days);
        var deliveries = await context.Deliveries.AsNoTracking()
            .Where(d => d.CreatedAt >= startDate)
            .ToListAsync();

        var trends = Enumerable.Range(0, days).Select(i =>
        {
            var date = startDate.AddDays(i).Date;
            return new
            {
                date = date.ToString("yyyy-MM-dd"),
                pending = deliveries.Count(d => d.CreatedAt.Date == date && d.Status == Atlas.Domain.Enums.DeliveryStatus.Pending),
                inTransit = deliveries.Count(d => d.CreatedAt.Date == date && d.Status == Atlas.Domain.Enums.DeliveryStatus.InTransit),
                completed = deliveries.Count(d => d.CreatedAt.Date == date && d.Status == Atlas.Domain.Enums.DeliveryStatus.Delivered),
                cancelled = deliveries.Count(d => d.CreatedAt.Date == date && d.Status == Atlas.Domain.Enums.DeliveryStatus.Cancelled)
            };
        }).ToList();

        return Ok(new { success = true, data = trends });
    }

    [HttpGet("maintenance-overview")]
    public async Task<IActionResult> GetMaintenanceOverview()
    {
        var workOrders = await context.WorkOrders.AsNoTracking().ToListAsync();
        
        var overview = new
        {
            totalWorkOrders = workOrders.Count,
            byStatus = Enum.GetValues<Atlas.Domain.Enums.MaintenanceStatus>().Select(status => new
            {
                status = status.ToString(),
                count = workOrders.Count(w => w.Status == status)
            }).ToList(),
            overdueCount = workOrders.Count(w => w.ScheduledDate < DateTime.UtcNow && w.Status != Atlas.Domain.Enums.MaintenanceStatus.Completed && w.Status != Atlas.Domain.Enums.MaintenanceStatus.Cancelled),
            totalEstimatedCost = workOrders.Sum(w => w.EstimatedCost),
            totalActualCost = workOrders.Where(w => w.ActualCost > 0).Sum(w => w.ActualCost)
        };

        return Ok(new { success = true, data = overview });
    }
}
