using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Dispatch;
using Atlas.Domain.Enums;
using Atlas.Domain.Exceptions;

namespace Atlas.Application.Features.Deliveries.Commands.UpdateDeliveryStatus;

public record UpdateDeliveryStatusCommand(long Id, DeliveryStatus NewStatus) : IRequest;

public class UpdateDeliveryStatusCommandHandler : IRequestHandler<UpdateDeliveryStatusCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateDeliveryStatusCommandHandler(IApplicationDbContext context)
        => _context = context;

    public async Task Handle(UpdateDeliveryStatusCommand request, CancellationToken cancellationToken)
    {
        var delivery = await _context.Deliveries
            .Include(d => d.Stops)
            .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

        if (delivery is null)
            throw new NotFoundException("Delivery", request.Id);

        // Validate status transition
        var validTransitions = delivery.Status switch
        {
            DeliveryStatus.Pending => new[] { DeliveryStatus.InTransit, DeliveryStatus.Cancelled },
            DeliveryStatus.InTransit => new[] { DeliveryStatus.ArrivedAtStop, DeliveryStatus.Cancelled },
            DeliveryStatus.ArrivedAtStop => new[] { DeliveryStatus.Delivered, DeliveryStatus.Failed, DeliveryStatus.Cancelled },
            _ => Array.Empty<DeliveryStatus>(),
        };

        if (!validTransitions.Contains(request.NewStatus))
            throw new Atlas.Domain.Exceptions.DomainException(
                $"Cannot transition delivery status from {delivery.Status} to {request.NewStatus}.");

        delivery.Status = request.NewStatus;

        if (request.NewStatus == DeliveryStatus.Delivered)
            delivery.ActualDeliveryDate = DateTime.UtcNow;

        if (request.NewStatus == DeliveryStatus.InTransit && delivery.ActualPickupDate is null)
            delivery.ActualPickupDate = DateTime.UtcNow;

        if (request.NewStatus == DeliveryStatus.ArrivedAtStop)
        {
            var firstUnvisitedStop = delivery.Stops
                .Where(s => s.ActualArrivalTime is null)
                .OrderBy(s => s.StopSequence)
                .FirstOrDefault();
            if (firstUnvisitedStop is not null)
                firstUnvisitedStop.ActualArrivalTime = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
