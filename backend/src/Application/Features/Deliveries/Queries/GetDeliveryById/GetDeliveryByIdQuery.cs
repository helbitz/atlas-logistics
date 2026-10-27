using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Deliveries.Queries.GetDeliveryById;

public record GetDeliveryByIdQuery(long Id) : IRequest<DeliveryDetailDto>;

public record DeliveryStopDto(
    long Id,
    int StopSequence,
    string AddressLine1,
    string City,
    string StateProvince,
    string PostalCode,
    double Latitude,
    double Longitude,
    int PackagesTotal,
    string? ContactName,
    string? ContactPhone
);

public record DeliveryDetailDto(
    long Id,
    string TrackingNumber,
    string Status,
    DateTime ScheduledPickupDate,
    DateTime? ActualPickupDate,
    DateTime ScheduledDeliveryDate,
    DateTime? ActualDeliveryDate,
    int Priority,
    string DeliveryType,
    decimal TotalWeightKg,
    int TotalPackages,
    long CustomerId,
    long OrganizationId,
    long? AssignedDriverId,
    long? AssignedVehicleId,
    List<DeliveryStopDto> Stops,
    DateTime CreatedAt
);

public class GetDeliveryByIdQueryHandler : IRequestHandler<GetDeliveryByIdQuery, DeliveryDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetDeliveryByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<DeliveryDetailDto> Handle(GetDeliveryByIdQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        // Cross-tenant ids resolve to the same NotFound as missing ones.
        var delivery = await _context.Deliveries.AsNoTracking()
            .Include(d => d.Stops)
            .FirstOrDefaultAsync(d => d.Id == request.Id && d.OrganizationId == organizationId, cancellationToken);

        if (delivery == null)
            throw new Atlas.Domain.Exceptions.NotFoundException("Delivery", request.Id);

        return new DeliveryDetailDto(
            delivery.Id,
            delivery.TrackingNumber,
            delivery.Status.ToString(),
            delivery.ScheduledPickupDate,
            delivery.ActualPickupDate,
            delivery.ScheduledDeliveryDate,
            delivery.ActualDeliveryDate,
            delivery.Priority,
            delivery.DeliveryType,
            delivery.TotalWeightKg,
            delivery.TotalPackages,
            delivery.CustomerId,
            delivery.OrganizationId,
            delivery.AssignedDriverId,
            delivery.AssignedVehicleId,
            delivery.Stops.OrderBy(s => s.StopSequence).Select(s => new DeliveryStopDto(
                s.Id, s.StopSequence, s.AddressLine1, s.City, s.StateProvince, s.PostalCode,
                s.Latitude, s.Longitude, s.PackagesTotal, s.ContactName, s.ContactPhone)).ToList(),
            delivery.CreatedAt
        );
    }
}
