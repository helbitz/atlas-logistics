using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Atlas.API.Hubs;

[Authorize]
public class TrackingHub : Hub
{
    public async Task SubscribeToVehicle(long vehicleId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"vehicle-{vehicleId}");
    }

    public async Task UnsubscribeFromVehicle(long vehicleId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"vehicle-{vehicleId}");
    }

    public async Task SubscribeToFleet()
    {
        var orgId = Context.User?.FindFirst("OrganizationId")?.Value;
        if (orgId != null)
            await Groups.AddToGroupAsync(Context.ConnectionId, $"fleet-{orgId}");
    }

    // Called by internal services to broadcast updates
    public static async Task BroadcastVehiclePosition(IHubContext<TrackingHub> hub, long vehicleId, long organizationId,
        double lat, double lng, decimal speed)
    {
        await hub.Clients.Group($"vehicle-{vehicleId}")
            .SendAsync("VehiclePositionUpdate", new { VehicleId = vehicleId, Latitude = lat, Longitude = lng, Speed = speed });

        // Broadcast to the org-scoped fleet group only (never to all clients).
        await hub.Clients.Group($"fleet-{organizationId}")
            .SendAsync("FleetMapUpdate", new { VehicleId = vehicleId, Latitude = lat, Longitude = lng });
    }
}
