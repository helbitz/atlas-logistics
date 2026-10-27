using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Drivers.Commands.CreateDriver;
using Atlas.Application.Features.Drivers.Commands.UpdateDriver;
using Atlas.Application.Features.Drivers.Commands.DeleteDriver;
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

    [HttpPut("{id}")]
    [Authorize(Roles = "FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> UpdateDriver(long id, [FromBody] DriverUpdateRequest request)
    {
        var command = new UpdateDriverCommand(
            id,
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone,
            request.LicenseNumber,
            request.LicenseClass,
            request.LicenseIssuedDate,
            request.LicenseExpiryDate,
            request.DateOfBirth,
            request.Status
        );
        var result = await mediator.Send(command);
        return Ok(new { success = true, data = result });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> DeleteDriver(long id)
    {
        var result = await mediator.Send(new DeleteDriverCommand(id));
        return Ok(new { success = true, data = result });
    }

    // Every field maps to a DriverProfile column, so anything accepted here is persisted.
    // Status travels as a member name ("OnDuty") via the JSON string enum converter
    // configured in Program.cs; omitted fields are left unchanged.
    public record DriverUpdateRequest(
        string? FirstName = null,
        string? LastName = null,
        string? Email = null,
        string? Phone = null,
        string? LicenseNumber = null,
        string? LicenseClass = null,
        DateTime? LicenseIssuedDate = null,
        DateTime? LicenseExpiryDate = null,
        DateTime? DateOfBirth = null,
        string? Status = null
    );
}
