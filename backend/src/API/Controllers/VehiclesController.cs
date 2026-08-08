using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Atlas.Application.Features.Vehicles.Commands.CreateVehicle;
using Atlas.Application.Features.Vehicles.Commands.UpdateVehicle;
using Atlas.Application.Features.Vehicles.Commands.DeleteVehicle;
using Atlas.Application.Features.Vehicles.Queries.GetVehicles;
using Atlas.Application.Features.Vehicles.Queries.GetVehicleById;

namespace Atlas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VehiclesController(ISender mediator) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetVehicles([FromQuery] GetVehiclesQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(new { success = true, data = result });
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetVehicle(long id)
    {
        var vehicle = await mediator.Send(new GetVehicleByIdQuery(id));
        return Ok(new { success = true, data = vehicle });
    }

    [HttpPost]
    [Authorize(Roles = "FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> CreateVehicle([FromBody] CreateVehicleCommand command)
    {
        var id = await mediator.Send(command);
        return CreatedAtAction(nameof(GetVehicle), new { id }, new { success = true, vehicleId = id });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> UpdateVehicle(long id, [FromBody] VehicleUpdateRequest request)
    {
        var command = new UpdateVehicleCommand(
            id,
            request.LicensePlate,
            request.Vin,
            request.Make,
            request.Model,
            request.Year,
            request.Type,
            request.Status,
            request.MaxWeightKg,
            request.VolumeCubicMeters,
            request.FuelType,
            request.TankCapacityLiters,
            request.GpsDeviceId,
            request.CurrentLatitude,
            request.CurrentLongitude,
            request.Notes,
            request.PhotoUrl
        );
        var result = await mediator.Send(command);
        return Ok(new { success = result });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "FleetManager,OrganizationOwner,PlatformOwner")]
    public async Task<IActionResult> DeleteVehicle(long id)
    {
        var result = await mediator.Send(new DeleteVehicleCommand(id));
        return Ok(new { success = result });
    }

    public record VehicleUpdateRequest(
        string? LicensePlate = null,
        string? Vin = null,
        string? Make = null,
        string? Model = null,
        int? Year = null,
        string? Type = null,
        string? Status = null,
        decimal? MaxWeightKg = null,
        decimal? VolumeCubicMeters = null,
        string? FuelType = null,
        decimal? TankCapacityLiters = null,
        string? GpsDeviceId = null,
        double? CurrentLatitude = null,
        double? CurrentLongitude = null,
        string? Notes = null,
        string? PhotoUrl = null
    );
}
