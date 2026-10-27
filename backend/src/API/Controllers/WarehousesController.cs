using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Warehouses.Commands.CreateWarehouse;
using Atlas.Application.Features.Warehouses.Queries.GetWarehouses;
using Atlas.Application.Features.Warehouses.Queries.GetWarehouseById;
using Atlas.Application.Features.Warehouses.Queries.GetWarehouseInventory;

namespace Atlas.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class WarehousesController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetWarehouses([FromQuery] GetWarehousesQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetWarehouse(long id)
    {
        var warehouse = await mediator.Send(new GetWarehouseByIdQuery(id));
        return Ok(new { success = true, data = warehouse });
    }

    [HttpGet("{id}/inventory")]
    public async Task<IActionResult> GetWarehouseInventory(long id)
    {
        var view = await mediator.Send(new GetWarehouseInventoryViewQuery(id));
        return Ok(new { success = true, data = view });
    }

    [HttpPost]
    [Authorize(Roles = "FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> CreateWarehouse([FromBody] CreateWarehouseCommand command)
    {
        var id = await mediator.Send(command);
        return CreatedAtAction(nameof(GetWarehouse), new { id }, new { success = true, warehouseId = id });
    }
}
