using System.Security.Claims;
using Atlas.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Atlas.API.Hubs;

/// <summary>
/// Live tracking hub. Connections are org-scoped: group membership is derived from the
/// caller's OrganizationId claim (never from client input), and subscribing to a single
/// vehicle is only allowed when that vehicle belongs to the caller's organization.
/// </summary>
[Authorize]
public class TrackingHub : Hub
{
    public const string OrganizationIdClaim = "OrganizationId";

    private readonly IApplicationDbContext _db;

    public TrackingHub(IApplicationDbContext db) => _db = db;

    private long? OrganizationId =>
        long.TryParse(Context.User?.FindFirst(OrganizationIdClaim)?.Value, out var v) && v > 0 ? v : null;

    // Hub methods deliberately take no CancellationToken parameter. The JSON hub protocol
    // counts every declared parameter (including an optional CancellationToken), so a
    // browser invocation such as SubscribeToFleet() failed with "Invocation provides 0
    // argument(s) but target expects 1" and live subscriptions never joined a group.
    // Context.ConnectionAborted is the cancellation token SignalR supplies per connection.
    public async Task SubscribeToVehicle(long vehicleId)
    {
        var organizationId = RequireOrganization();

        var belongsToCaller = await _db.Vehicles.AsNoTracking()
            .AnyAsync(v => v.Id == vehicleId && v.OrganizationId == organizationId, Context.ConnectionAborted);

        if (!belongsToCaller)
            // Same answer for "not yours" and "does not exist" — vehicle ids must not be enumerable.
            throw new HubException("Vehicle not found.");

        await Groups.AddToGroupAsync(Context.ConnectionId, $"vehicle-{vehicleId}", Context.ConnectionAborted);
    }

    public async Task UnsubscribeFromVehicle(long vehicleId)
    {
        RequireOrganization();
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"vehicle-{vehicleId}", Context.ConnectionAborted);
    }

    public async Task SubscribeToFleet()
    {
        var organizationId = RequireOrganization();
        await Groups.AddToGroupAsync(Context.ConnectionId, $"fleet-{organizationId}", Context.ConnectionAborted);
    }

    private long RequireOrganization() =>
        OrganizationId ?? throw new HubException("The authenticated account is not linked to an organization.");

    /// <summary>
    /// Called by the ingest path to push a position to the vehicle's own subscribers and to
    /// the owning organization's fleet group. Never broadcast to <c>Clients.All</c>.
    /// </summary>
    public static async Task BroadcastVehiclePosition(IHubContext<TrackingHub> hub, long vehicleId, long organizationId,
        double lat, double lng, decimal speed)
    {
        await hub.Clients.Group($"vehicle-{vehicleId}")
            .SendAsync("VehiclePositionUpdate", new { VehicleId = vehicleId, Latitude = lat, Longitude = lng, Speed = speed });

        await hub.Clients.Group($"fleet-{organizationId}")
            .SendAsync("FleetMapUpdate", new { VehicleId = vehicleId, Latitude = lat, Longitude = lng });
    }
}
