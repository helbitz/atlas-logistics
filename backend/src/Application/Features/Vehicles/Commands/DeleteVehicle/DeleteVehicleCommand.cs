using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Vehicles.Commands.DeleteVehicle;

public record DeleteVehicleCommand(long Id) : IRequest<bool>;

public class DeleteVehicleCommandHandler : IRequestHandler<DeleteVehicleCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteVehicleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteVehicleCommand request, CancellationToken cancellationToken)
    {
        var vehicle = await _context.Vehicles.FindAsync(request.Id);
        
        if (vehicle == null)
            throw new Atlas.Domain.Exceptions.NotFoundException("Vehicle", request.Id);

        // Soft delete
        vehicle.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
