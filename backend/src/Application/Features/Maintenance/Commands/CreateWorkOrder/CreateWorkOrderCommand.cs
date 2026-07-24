using MediatR;
using FluentValidation;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Maintenance.Commands.CreateWorkOrder;

public record CreateWorkOrderCommand(
    long VehicleId,
    string MaintenanceType,
    string Description,
    int Priority = 0,
    DateTime ScheduledDate = default,
    decimal EstimatedCost = 0m,
    string? VendorName = null,
    long OrganizationId = 0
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

    public CreateWorkOrderCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<long> Handle(CreateWorkOrderCommand request, CancellationToken cancellationToken)
    {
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
            OrganizationId = request.OrganizationId,
        };

        _context.WorkOrders.Add(workOrder);
        await _context.SaveChangesAsync(cancellationToken);
        return workOrder.Id;
    }
}
