using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Maintenance.Commands.CreateWorkOrder;
using Atlas.Application.Features.Maintenance.Queries.GetInspections;
using Atlas.Application.Features.Maintenance.Queries.GetWorkOrders;

namespace Atlas.API.Controllers;

[ApiController]
[Authorize(Roles = "Driver,FleetManager,Dispatcher,OrganizationOwner,PlatformOwner")]
[Route("api/[controller]")]
public class MaintenanceController(ISender mediator) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetWorkOrders([FromQuery] GetWorkOrdersQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(new { success = true, data = result });
    }

    /// <summary>
    /// Inspections were queried by the Application layer but never exposed, which left the
    /// Inspections page rendering a hard-coded "no inspections" message.
    /// </summary>
    [HttpGet("inspections")]
    [Authorize]
    public async Task<IActionResult> GetInspections([FromQuery] GetInspectionsQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(new { success = true, data = result });
    }

    [HttpPost]
    public async Task<IActionResult> CreateWorkOrder([FromBody] CreateWorkOrderCommand command)
    {
        var id = await mediator.Send(command);
        return CreatedAtAction(nameof(GetWorkOrders), new { }, new { success = true, workOrderId = id });
    }
}
