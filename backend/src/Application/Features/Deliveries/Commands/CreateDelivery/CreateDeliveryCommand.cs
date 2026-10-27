using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Exceptions;

namespace Atlas.Application.Features.Deliveries.Commands.CreateDelivery;

// OrganizationId is deliberately absent: the owning organization comes from the
// authenticated caller (ICurrentUserService), never from the request body.
public record CreateDeliveryCommand(
    DateTime ScheduledPickupDate,
    DateTime ScheduledDeliveryDate,
    int Priority = 0,
    string DeliveryType = "Standard",
    decimal TotalWeightKg = 0,
    int TotalPackages = 0,
    long CustomerId = 0,
    List<CreateStopDto>? Stops = null
) : IRequest<long>;

public record CreateStopDto(
    string AddressLine1,
    string City,
    string StateProvince,
    string PostalCode,
    double Latitude,
    double Longitude,
    int PackagesCount = 1,
    string? ContactName = null,
    string? ContactPhone = null
);

public class CreateDeliveryCommandHandler : IRequestHandler<CreateDeliveryCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateDeliveryCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<long> Handle(CreateDeliveryCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var customerExists = await _context.Customers.AsNoTracking()
            .AnyAsync(c => c.Id == request.CustomerId && c.OrganizationId == organizationId, cancellationToken);

        if (!customerExists)
            throw new DomainException("INVALID_CUSTOMER", "Customer does not exist.");

        var trackingNumber = $"DLV-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(10000, 99999)}";
        
        var delivery = new Atlas.Domain.Entities.Dispatch.Delivery
        {
            TrackingNumber = trackingNumber,
            Status = Atlas.Domain.Enums.DeliveryStatus.Pending,
            ScheduledPickupDate = request.ScheduledPickupDate,
            ScheduledDeliveryDate = request.ScheduledDeliveryDate,
            Priority = request.Priority,
            DeliveryType = request.DeliveryType,
            TotalWeightKg = request.TotalWeightKg,
            TotalPackages = request.TotalPackages,
            CustomerId = request.CustomerId,
            OrganizationId = organizationId,
        };

        if (request.Stops != null)
        {
            foreach (var stop in request.Stops.Select((s, i) => new { Stop = s, Index = i }))
            {
                delivery.Stops.Add(new Atlas.Domain.Entities.Dispatch.DeliveryStop
                {
                    StopSequence = stop.Index + 1,
                    AddressLine1 = stop.Stop.AddressLine1,
                    City = stop.Stop.City,
                    StateProvince = stop.Stop.StateProvince,
                    PostalCode = stop.Stop.PostalCode,
                    Latitude = stop.Stop.Latitude,
                    Longitude = stop.Stop.Longitude,
                    PackagesTotal = stop.Stop.PackagesCount,
                    ContactName = stop.Stop.ContactName,
                    ContactPhone = stop.Stop.ContactPhone,
                });
            }
        }

        _context.Deliveries.Add(delivery);
        await _context.SaveChangesAsync(cancellationToken);
        return delivery.Id;
    }
}
