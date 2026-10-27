using MediatR;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Exceptions;

namespace Atlas.Application.Features.Maintenance.Commands.CreateWorkOrder;

public record CreateWorkOrderCommand(
    long VehicleId,
    string MaintenanceType,
    string Description,
    int Priority = 0,
    DateTime ScheduledDate = default,
    decimal EstimatedCost = 0m,
    string? VendorName = null
) : IRequest<long>;

public class CreateWorkOrderCommandValidator : AbstractValidator<CreateWorkOrderCommand>
{
    public CreateWorkOrderCommandValidator()
    {
        RuleFor(x => x.VehicleId).GreaterThan(0);
        RuleFor(x => x.MaintenanceType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.Priority).InclusiveBetween(0, 3);
    }
}

public class CreateWorkOrderCommandHandler : IRequestHandler<CreateWorkOrderCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateWorkOrderCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<long> Handle(CreateWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        // A vehicle owned by another organization is reported as missing, never as forbidden.
        var vehicleExists = await _context.Vehicles.AsNoTracking()
            .AnyAsync(v => v.Id == request.VehicleId && v.OrganizationId == organizationId, cancellationToken);

        if (!vehicleExists)
            throw new NotFoundException("Vehicle", request.VehicleId);

        var workOrder = new Atlas.Domain.Entities.Maintenance.WorkOrder
        {
            WorkOrderNumber = $"WO-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(10000, 99999)}",
            VehicleId = request.VehicleId,
            Status = Atlas.Domain.Enums.MaintenanceStatus.Scheduled,
            MaintenanceType = request.MaintenanceType,
            Description = request.Description,
            Priority = request.Priority,
            ScheduledDate = request.ScheduledDate == default ? DateTime.UtcNow.AddDays(7) : request.ScheduledDate,
            EstimatedCost = request.EstimatedCost,
            VendorName = request.VendorName,
            OrganizationId = organizationId,
        };

        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync(cancellationToken);
        return workOrder.Id;
    }
}
