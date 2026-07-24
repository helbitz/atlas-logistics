using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Dashboard.Queries.GetDashboardStats;
using Atlas.Application.Features.Dashboard.Queries.GetFleetSummary;
using Atlas.Application.Features.Dashboard.Queries.GetDeliveryTrends;
using Atlas.Application.Features.Dashboard.Queries.GetMaintenanceOverview;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController(ISender mediator) : ControllerBase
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
        var summary = await mediator.Send(new GetFleetSummaryQuery());
        return Ok(new { success = true, data = summary });
    }

    [HttpGet("delivery-trends")]
    public async Task<IActionResult> GetDeliveryTrends([FromQuery] int days = 30)
    {
        var trends = await mediator.Send(new GetDeliveryTrendsQuery(days));
        return Ok(new { success = true, data = trends });
    }

    [HttpGet("maintenance-overview")]
    public async Task<IActionResult> GetMaintenanceOverview()
    {
        var overview = await mediator.Send(new GetMaintenanceOverviewQuery());
        return Ok(new { success = true, data = overview });
    }
}
