using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Drivers.Commands.DeleteDriver;

public record DeleteDriverCommand(long Id) : IRequest<bool>;

public class DeleteDriverCommandHandler : IRequestHandler<DeleteDriverCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteDriverCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(DeleteDriverCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var driver = await _context.Drivers
            .FirstOrDefaultAsync(d => d.Id == request.Id && d.OrganizationId == organizationId, cancellationToken);

        if (driver == null)
            throw new Atlas.Domain.Exceptions.NotFoundException("Driver", request.Id);

        // Soft delete — historical deliveries keep referencing the driver row.
        driver.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
