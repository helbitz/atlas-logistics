using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Vehicles.Commands.DeleteVehicle;

public record DeleteVehicleCommand(long Id) : IRequest<bool>;

public class DeleteVehicleCommandHandler : IRequestHandler<DeleteVehicleCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteVehicleCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(DeleteVehicleCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == request.Id && v.OrganizationId == organizationId, cancellationToken);
        
        if (vehicle == null)
            throw new Atlas.Domain.Exceptions.NotFoundException("Vehicle", request.Id);

        // Soft delete
        vehicle.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
