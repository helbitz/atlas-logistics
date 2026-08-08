using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Dashboard.Queries.GetDashboardStats;
using Atlas.Application.Features.Dashboard.Queries.GetFleetSummary;
using Atlas.Application.Features.Dashboard.Queries.GetDeliveryTrends;
using Atlas.Application.Features.Dashboard.Queries.GetMaintenanceOverview;
using System.Linq;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(ISender mediator) : ControllerBase
{
    [HttpGet("stats")]
    [AllowAnonymous]
    public async Task<IActionResult> GetStats()
    {
        var stats = await mediator.Send(new GetDashboardStatsQuery());
        return Ok(new { success = true, data = stats });
    }

    [HttpGet("delivery-trends")]
    [AllowAnonymous]
    public async Task<IActionResult> GetDeliveryTrends([FromQuery] int days = 30)
    {
      var trends = await mediator.Send(new GetDeliveryTrendsQuery(days));
      return Ok(new { success = true, data = trends });
    }

    [HttpGet("delivery-trends/chart")]
    [AllowAnonymous]
    public async Task<IActionResult> GetDeliveryTrendsChart([FromQuery] int days = 30)
    {
      var trends = await mediator.Send(new GetDeliveryTrendsQuery(days));
      var labels = trends.Select(t => t.Date).ToArray();
      var values = trends.Select(t => t.Completed).ToArray();
      var pending = trends.Select(t => t.Pending).ToArray();
      var inTransit = trends.Select(t => t.InTransit).ToArray();
      return Ok(new { success = true, data = new { labels, values, pending, inTransit } });
    }

    [HttpGet("fleet-summary")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFleetSummary()
    {
      var summary = await mediator.Send(new GetFleetSummaryQuery());
      return Ok(new { success = true, data = summary });
    }

    [HttpGet("fleet-summary/chart")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFleetSummaryChart()
    {
      var summary = await mediator.Send(new GetFleetSummaryQuery());
      var labels = summary.ByStatus.Select(s => s.Status).ToArray();
      var values = summary.ByStatus.Select(s => s.Count).ToArray();
      return Ok(new { success = true, data = new { labels, values } });
    }

    [HttpGet("maintenance-overview")]
    [AllowAnonymous]
    public async Task<IActionResult> GetMaintenanceOverview()
    {
      var overview = await mediator.Send(new GetMaintenanceOverviewQuery());
      return Ok(new { success = true, data = overview });
    }
}
