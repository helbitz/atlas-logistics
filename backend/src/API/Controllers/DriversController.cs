using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Drivers.Commands.CreateDriver;
using Atlas.Application.Features.Drivers.Queries.GetDrivers;
using Atlas.Application.Features.Drivers.Queries.GetDriverById;

namespace Atlas.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DriversController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetDrivers([FromQuery] GetDriversQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDriver(long id)
    {
        var driver = await mediator.Send(new GetDriverByIdQuery(id));
        return Ok(new { success = true, data = driver });
    }

    [HttpPost]
    [Authorize(Roles = "FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> CreateDriver([FromBody] CreateDriverCommand command)
    {
        var id = await mediator.Send(command);
        return CreatedAtAction(nameof(GetDriver), new { id }, new { success = true, driverId = id });
    }
}
