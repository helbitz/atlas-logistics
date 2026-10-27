using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Deliveries.Queries.GetDeliveryStops;

public record GetDeliveryStopsQuery(long DeliveryId) : IRequest<List<DeliveryStopDetailDto>>;

public record DeliveryStopDetailDto(
    long Id,
    long DeliveryId,
    int StopSequence,
    string AddressLine1,
    string? AddressLine2,
    string City,
    string StateProvince,
    string PostalCode,
    string Country,
    double Latitude,
    double Longitude,
    string? ContactName,
    string? ContactPhone,
    DateTime? ScheduledArrivalTime,
    DateTime? ActualArrivalTime,
    DateTime? ScheduledDepartureTime,
    DateTime? ActualDepartureTime,
    string StopStatus,
    int PackagesDelivered,
    int PackagesTotal,
    string? ProofOfDeliveryUrl,
    string? DeliveryNotes
);

public class GetDeliveryStopsQueryHandler : IRequestHandler<GetDeliveryStopsQuery, List<DeliveryStopDetailDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetDeliveryStopsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<DeliveryStopDetailDto>> Handle(GetDeliveryStopsQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        // Cross-tenant ids resolve to the same NotFound as missing ones.
        var deliveryExists = await _context.Deliveries.AsNoTracking()
            .AnyAsync(d => d.Id == request.DeliveryId && d.OrganizationId == organizationId, cancellationToken);

        if (!deliveryExists)
            throw new Atlas.Domain.Exceptions.NotFoundException("Delivery", request.DeliveryId);

        var stops = await _context.DeliveryStops.AsNoTracking()
            .Where(s => s.DeliveryId == request.DeliveryId)
            .OrderBy(s => s.StopSequence)
            .ToListAsync(cancellationToken);

        // Project into DTOs — RecipientSignature stays out of the payload on purpose,
        // mirroring GetDeliveryById's stop projection.
        return stops.Select(s => new DeliveryStopDetailDto(
            s.Id, s.DeliveryId, s.StopSequence,
            s.AddressLine1, s.AddressLine2, s.City, s.StateProvince, s.PostalCode, s.Country,
            s.Latitude, s.Longitude, s.ContactName, s.ContactPhone,
            s.ScheduledArrivalTime, s.ActualArrivalTime, s.ScheduledDepartureTime, s.ActualDepartureTime,
            s.StopStatus, s.PackagesDelivered, s.PackagesTotal, s.ProofOfDeliveryUrl, s.DeliveryNotes
        )).ToList();
    }
}
