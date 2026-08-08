using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Deliveries.Commands.CreateDelivery;
using Atlas.Application.Features.Deliveries.Commands.UpdateDeliveryStatus;
using Atlas.Application.Features.Deliveries.Queries.GetDeliveries;
using Atlas.Application.Features.Deliveries.Queries.GetDeliveryById;
using Atlas.Application.Features.Deliveries.Queries.TrackByTrackingNumber;
using Atlas.Domain.Enums;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeliveriesController(ISender mediator) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetDeliveries([FromQuery] GetDeliveriesQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(new { success = true, data = result });
    }

    // Specific route must come BEFORE parameterized route to avoid being shadowed by {id}
    [HttpGet("tracking/{trackingNumber}")]
    [AllowAnonymous]
    public async Task<IActionResult> Track(string trackingNumber)
    {
        var delivery = await mediator.Send(new TrackByTrackingNumberQuery(trackingNumber));
        return Ok(new { success = true, data = delivery });
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetDelivery(long id)
    {
        var delivery = await mediator.Send(new GetDeliveryByIdQuery(id));
        return Ok(new { success = true, data = delivery });
    }

    [HttpPost]
    [Authorize(Roles = "Dispatcher,FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> CreateDelivery([FromBody] CreateDeliveryCommand command)
    {
        var id = await mediator.Send(command);
        return CreatedAtAction(nameof(GetDelivery), new { id }, new { success = true, deliveryId = id });
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Dispatcher,FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateDeliveryStatusRequest request)
    {
        await mediator.Send(new UpdateDeliveryStatusCommand(id, request.NewStatus));
        return Ok(new { success = true });
    }

    public record UpdateDeliveryStatusRequest(DeliveryStatus NewStatus);
}
