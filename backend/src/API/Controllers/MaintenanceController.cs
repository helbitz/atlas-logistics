using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Maintenance.Commands.CreateWorkOrder;
using Atlas.Application.Features.Maintenance.Queries.GetWorkOrders;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaintenanceController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetWorkOrders([FromQuery] GetWorkOrdersQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(new { success = true, data = result });
    }

    [HttpPost]
    [Authorize(Roles = "FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> CreateWorkOrder([FromBody] CreateWorkOrderCommand command)
    {
        var id = await mediator.Send(command);
        return Ok(new { success = true, workOrderId = id });
    }
}
