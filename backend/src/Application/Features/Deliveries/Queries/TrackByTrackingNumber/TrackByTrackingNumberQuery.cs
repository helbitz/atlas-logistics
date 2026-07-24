using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Deliveries.Queries.TrackByTrackingNumber;

public record TrackByTrackingNumberQuery(string TrackingNumber) : IRequest<DeliveryTrackDto>;

public record DeliveryStopDto(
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

public record DeliveryTrackDto(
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
    List<DeliveryStopDto> Stops,
    DateTime CreatedAt
);

public class TrackByTrackingNumberQueryHandler : IRequestHandler<TrackByTrackingNumberQuery, DeliveryTrackDto>
{
    private readonly IApplicationDbContext _context;

    public TrackByTrackingNumberQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DeliveryTrackDto> Handle(TrackByTrackingNumberQuery request, CancellationToken cancellationToken)
    {
        var delivery = await _context.Deliveries.AsNoTracking()
            .Include(d => d.Stops)
            .FirstOrDefaultAsync(d => d.TrackingNumber == request.TrackingNumber, cancellationToken);

        if (delivery == null)
            throw new Atlas.Domain.Exceptions.NotFoundException($"Delivery with tracking number {request.TrackingNumber}", 0L);

        return new DeliveryTrackDto(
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
            delivery.Stops.OrderBy(s => s.StopSequence).Select(s => new DeliveryStopDto(
                s.StopSequence, s.AddressLine1, s.City, s.StateProvince, s.PostalCode,
                s.Latitude, s.Longitude, s.PackagesTotal, s.ContactName, s.ContactPhone)).ToList(),
            delivery.CreatedAt
        );
    }
}
