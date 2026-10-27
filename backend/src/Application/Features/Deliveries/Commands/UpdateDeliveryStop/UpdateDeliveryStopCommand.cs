using MediatR;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Deliveries.Commands.UpdateDeliveryStop;

// DeliveryId comes from the route; the stop is loaded through it, so a stop of another
// tenant's delivery is indistinguishable from a missing one.
public record UpdateDeliveryStopCommand(
    long DeliveryId,
    long StopId,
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
) : IRequest<bool>;

public class UpdateDeliveryStopCommandValidator : AbstractValidator<UpdateDeliveryStopCommand>
{
    public UpdateDeliveryStopCommandValidator()
    {
        RuleFor(x => x.DeliveryId).GreaterThan(0);
        RuleFor(x => x.StopId).GreaterThan(0);
        RuleFor(x => x.StopSequence).GreaterThan(0).When(x => x.StopSequence.HasValue);
        RuleFor(x => x.PackagesDelivered).GreaterThanOrEqualTo(0).When(x => x.PackagesDelivered.HasValue);
        RuleFor(x => x.PackagesTotal).GreaterThanOrEqualTo(0).When(x => x.PackagesTotal.HasValue);
        RuleFor(x => x.StopStatus)
            .Must(BeValidStopStatus)
            .WithMessage("'StopStatus' must be one of Pending, InProgress, Completed, Failed, Delivered.")
            .When(x => !string.IsNullOrEmpty(x.StopStatus));
    }

    // StopStatus is a plain string on the entity ("Pending, InProgress, Completed, Failed"
    // plus "Delivered", which the delivery status flow writes on completion).
    private static readonly string[] AllowedStopStatuses =
        ["Pending", "InProgress", "Completed", "Failed", "Delivered"];

    private static bool BeValidStopStatus(string? value)
        => value != null && AllowedStopStatuses.Contains(value, StringComparer.OrdinalIgnoreCase);
}

public class UpdateDeliveryStopCommandHandler : IRequestHandler<UpdateDeliveryStopCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateDeliveryStopCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(UpdateDeliveryStopCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        // Cross-tenant ids resolve to the same NotFound as missing ones.
        var deliveryExists = await _context.Deliveries.AsNoTracking()
            .AnyAsync(d => d.Id == request.DeliveryId && d.OrganizationId == organizationId, cancellationToken);

        if (!deliveryExists)
            throw new Atlas.Domain.Exceptions.NotFoundException("Delivery", request.DeliveryId);

        var stop = await _context.DeliveryStops
            .FirstOrDefaultAsync(s => s.Id == request.StopId && s.DeliveryId == request.DeliveryId, cancellationToken);

        if (stop == null)
            throw new Atlas.Domain.Exceptions.NotFoundException("DeliveryStop", request.StopId);

        if (request.StopSequence.HasValue && request.StopSequence.Value != stop.StopSequence)
        {
            if (await _context.DeliveryStops.AnyAsync(
                    s => s.DeliveryId == request.DeliveryId
                         && s.StopSequence == request.StopSequence.Value
                         && s.Id != request.StopId,
                    cancellationToken))
                throw new Atlas.Domain.Exceptions.DomainException(
                    "DUPLICATE_STOP_SEQUENCE",
                    $"Stop sequence {request.StopSequence.Value} already exists for this delivery.");

            stop.StopSequence = request.StopSequence.Value;
        }

        if (!string.IsNullOrEmpty(request.AddressLine1)) stop.AddressLine1 = request.AddressLine1;
        if (request.AddressLine2 != null) stop.AddressLine2 = request.AddressLine2;
        if (!string.IsNullOrEmpty(request.City)) stop.City = request.City;
        if (!string.IsNullOrEmpty(request.StateProvince)) stop.StateProvince = request.StateProvince;
        if (!string.IsNullOrEmpty(request.PostalCode)) stop.PostalCode = request.PostalCode;
        if (!string.IsNullOrEmpty(request.Country)) stop.Country = request.Country;
        if (request.Latitude.HasValue) stop.Latitude = request.Latitude.Value;
        if (request.Longitude.HasValue) stop.Longitude = request.Longitude.Value;
        if (request.ContactName != null) stop.ContactName = request.ContactName;
        if (request.ContactPhone != null) stop.ContactPhone = request.ContactPhone;
        if (request.ScheduledArrivalTime.HasValue) stop.ScheduledArrivalTime = request.ScheduledArrivalTime.Value;
        if (request.ScheduledDepartureTime.HasValue) stop.ScheduledDepartureTime = request.ScheduledDepartureTime.Value;
        if (!string.IsNullOrEmpty(request.StopStatus)) stop.StopStatus = request.StopStatus;
        if (request.PackagesDelivered.HasValue) stop.PackagesDelivered = request.PackagesDelivered.Value;
        if (request.PackagesTotal.HasValue) stop.PackagesTotal = request.PackagesTotal.Value;
        if (request.ProofOfDeliveryUrl != null) stop.ProofOfDeliveryUrl = request.ProofOfDeliveryUrl;
        if (request.DeliveryNotes != null) stop.DeliveryNotes = request.DeliveryNotes;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
