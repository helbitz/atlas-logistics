using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Deliveries.Commands.CreateDelivery;
using Atlas.Application.Features.Deliveries.Commands.CreateDeliveryStop;
using Atlas.Application.Features.Deliveries.Commands.DeleteDeliveryStop;
using Atlas.Application.Features.Deliveries.Commands.UpdateDeliveryStatus;
using Atlas.Application.Features.Deliveries.Commands.UpdateDeliveryStop;
using Atlas.Application.Features.Deliveries.Queries.GetDeliveryStops;
using Atlas.Application.Features.Deliveries.Queries.GetDeliveries;
using Atlas.Application.Features.Deliveries.Queries.GetDeliveryById;
using Atlas.Application.Features.Deliveries.Queries.TrackByTrackingNumber;
using Atlas.Domain.Enums;

namespace Atlas.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DeliveriesController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetDeliveries([FromQuery] GetDeliveriesQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(new { success = true, data = result });
    }

    // Specific route must come BEFORE parameterized route to avoid being shadowed by {id}
    [HttpGet("tracking/{trackingNumber}")]
    public async Task<IActionResult> Track(string trackingNumber)
    {
        var delivery = await mediator.Send(new TrackByTrackingNumberQuery(trackingNumber));
        return Ok(new { success = true, data = delivery });
    }

    [HttpGet("{id}")]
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

    [HttpGet("{id}/stops")]
    public async Task<IActionResult> GetStops(long id)
    {
        var stops = await mediator.Send(new GetDeliveryStopsQuery(id));
        return Ok(new { success = true, data = stops });
    }

    [HttpPost("{id}/stops")]
    [Authorize(Roles = "Dispatcher,FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> CreateStop(long id, [FromBody] StopCreateRequest request)
    {
        var command = new CreateDeliveryStopCommand(
            id,
            request.AddressLine1,
            request.City,
            request.StateProvince,
            request.PostalCode,
            request.Latitude,
            request.Longitude,
            request.StopSequence,
            request.AddressLine2,
            request.Country,
            request.ContactName,
            request.ContactPhone,
            request.ScheduledArrivalTime,
            request.ScheduledDepartureTime,
            request.PackagesTotal
        );
        var stopId = await mediator.Send(command);
        return CreatedAtAction(nameof(GetStops), new { id }, new { success = true, stopId });
    }

    [HttpPut("{deliveryId}/stops/{stopId}")]
    [Authorize(Roles = "Dispatcher,FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> UpdateStop(long deliveryId, long stopId, [FromBody] StopUpdateRequest request)
    {
        var command = new UpdateDeliveryStopCommand(
            deliveryId,
            stopId,
            request.StopSequence,
            request.AddressLine1,
            request.AddressLine2,
            request.City,
            request.StateProvince,
            request.PostalCode,
            request.Country,
            request.Latitude,
            request.Longitude,
            request.ContactName,
            request.ContactPhone,
            request.ScheduledArrivalTime,
            request.ScheduledDepartureTime,
            request.StopStatus,
            request.PackagesDelivered,
            request.PackagesTotal,
            request.ProofOfDeliveryUrl,
            request.DeliveryNotes
        );
        var result = await mediator.Send(command);
        return Ok(new { success = true, data = result });
    }

    [HttpDelete("{deliveryId}/stops/{stopId}")]
    [Authorize(Roles = "Dispatcher,FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> DeleteStop(long deliveryId, long stopId)
    {
        var result = await mediator.Send(new DeleteDeliveryStopCommand(deliveryId, stopId));
        return Ok(new { success = true, data = result });
    }

    public record UpdateDeliveryStatusRequest(DeliveryStatus NewStatus);

    // DeliveryId/StopId come from the route, never the body.
    public record StopCreateRequest(
        string AddressLine1,
        string City,
        string StateProvince,
        string PostalCode,
        double Latitude,
        double Longitude,
        int? StopSequence = null,
        string? AddressLine2 = null,
        string? Country = null,
        string? ContactName = null,
        string? ContactPhone = null,
        DateTime? ScheduledArrivalTime = null,
        DateTime? ScheduledDepartureTime = null,
        int PackagesTotal = 1
    );

    public record StopUpdateRequest(
        int? StopSequence = null,
        string? AddressLine1 = null,
        string? AddressLine2 = null,
        string? City = null,
        string? StateProvince = null,
        string? PostalCode = null,
        string? Country = null,
        double? Latitude = null,
        double? Longitude = null,
        string? ContactName = null,
        string? ContactPhone = null,
        DateTime? ScheduledArrivalTime = null,
        DateTime? ScheduledDepartureTime = null,
        string? StopStatus = null,
        int? PackagesDelivered = null,
        int? PackagesTotal = null,
        string? ProofOfDeliveryUrl = null,
        string? DeliveryNotes = null
    );
}
