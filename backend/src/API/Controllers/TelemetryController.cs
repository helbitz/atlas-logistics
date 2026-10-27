using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Atlas.API.Hubs;
using Atlas.Application.Features.Fleet.VehicleTelemetry.Commands.IngestVehicleTelemetry;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
// Driver is included: pushing GPS from the driver app is the primary ingest path.
// The handler verifies the vehicle belongs to the caller's organization.
[Authorize(Roles = "Driver,FleetManager,Dispatcher,OrganizationOwner,PlatformOwner")]
public class TelemetryController(ISender mediator, IHubContext<TrackingHub> hubContext) : ControllerBase
{
    [HttpPost("ingest")]
    public async Task<IActionResult> Ingest([FromBody] IngestVehicleTelemetryCommand command)
    {
        var result = await mediator.Send(command);

        // Push the position to subscribed clients (vehicle group + org fleet group).
        await TrackingHub.BroadcastVehiclePosition(
            hubContext,
            result.VehicleId,
            result.OrganizationId,
            result.Latitude,
            result.Longitude,
            result.SpeedKmh);

        return Ok(new { success = true, data = result });
    }
}
