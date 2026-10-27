using MediatR;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Deliveries.Commands.CreateDeliveryStop;

// DeliveryId comes from the route, the owning organization from the caller —
// a stop has no OrganizationId column of its own, it is scoped through its delivery.
public record CreateDeliveryStopCommand(
    long DeliveryId,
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
) : IRequest<long>;

public class CreateDeliveryStopCommandValidator : AbstractValidator<CreateDeliveryStopCommand>
{
    public CreateDeliveryStopCommandValidator()
    {
        RuleFor(x => x.DeliveryId).GreaterThan(0);
        RuleFor(x => x.AddressLine1).NotEmpty();
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.StateProvince).NotEmpty();
        RuleFor(x => x.PostalCode).NotEmpty();
        RuleFor(x => x.StopSequence).GreaterThan(0).When(x => x.StopSequence.HasValue);
        RuleFor(x => x.PackagesTotal).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ScheduledDepartureTime)
            .GreaterThan(x => x.ScheduledArrivalTime)
            .WithMessage("Scheduled departure must be later than the scheduled arrival.")
            .When(x => x.ScheduledDepartureTime.HasValue && x.ScheduledArrivalTime.HasValue);
    }
}

public class CreateDeliveryStopCommandHandler : IRequestHandler<CreateDeliveryStopCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateDeliveryStopCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<long> Handle(CreateDeliveryStopCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        // Cross-tenant ids resolve to the same NotFound as missing ones.
        var deliveryExists = await _context.Deliveries.AsNoTracking()
            .AnyAsync(d => d.Id == request.DeliveryId && d.OrganizationId == organizationId, cancellationToken);

        if (!deliveryExists)
            throw new Atlas.Domain.Exceptions.NotFoundException("Delivery", request.DeliveryId);

        // An omitted sequence continues the delivery's numbering; the (DeliveryId, StopSequence)
        // unique index is the final arbiter if two requests race past this check.
        var maxSequence = await _context.DeliveryStops
            .Where(s => s.DeliveryId == request.DeliveryId)
            .Select(s => (int?)s.StopSequence)
            .MaxAsync(cancellationToken) ?? 0;

        var stopSequence = request.StopSequence ?? maxSequence + 1;

        if (await _context.DeliveryStops.AnyAsync(
                s => s.DeliveryId == request.DeliveryId && s.StopSequence == stopSequence,
                cancellationToken))
            throw new Atlas.Domain.Exceptions.DomainException(
                "DUPLICATE_STOP_SEQUENCE",
                $"Stop sequence {stopSequence} already exists for this delivery.");

        var stop = new Atlas.Domain.Entities.Dispatch.DeliveryStop
        {
            DeliveryId = request.DeliveryId,
            StopSequence = stopSequence,
            AddressLine1 = request.AddressLine1,
            AddressLine2 = request.AddressLine2,
            City = request.City,
            StateProvince = request.StateProvince,
            PostalCode = request.PostalCode,
            Country = string.IsNullOrEmpty(request.Country) ? "US" : request.Country,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            ContactName = request.ContactName,
            ContactPhone = request.ContactPhone,
            ScheduledArrivalTime = request.ScheduledArrivalTime,
            ScheduledDepartureTime = request.ScheduledDepartureTime,
            PackagesTotal = request.PackagesTotal,
        };

        _context.DeliveryStops.Add(stop);
        await _context.SaveChangesAsync(cancellationToken);
        return stop.Id;
    }
}
