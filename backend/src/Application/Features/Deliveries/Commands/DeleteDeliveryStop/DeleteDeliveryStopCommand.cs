using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Deliveries.Commands.DeleteDeliveryStop;

public record DeleteDeliveryStopCommand(long DeliveryId, long StopId) : IRequest<bool>;

public class DeleteDeliveryStopCommandHandler : IRequestHandler<DeleteDeliveryStopCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteDeliveryStopCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(DeleteDeliveryStopCommand request, CancellationToken cancellationToken)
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

        // DeliveryStop is a BaseEntity, not soft-deletable — the row is removed outright.
        _context.DeliveryStops.Remove(stop);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
