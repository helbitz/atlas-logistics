using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Maintenance;
using Atlas.Domain.Enums;

namespace Atlas.Application.Features.Dashboard.Queries.GetMaintenanceOverview;

public record GetMaintenanceOverviewQuery : IRequest<MaintenanceOverviewDto>;

public record MaintenanceOverviewDto(
    int TotalWorkOrders,
    List<StatusCount> ByStatus,
    int OverdueCount,
    decimal TotalEstimatedCost,
    decimal TotalActualCost
);

public record StatusCount(string Status, int Count);

public class GetMaintenanceOverviewQueryHandler : IRequestHandler<GetMaintenanceOverviewQuery, MaintenanceOverviewDto>
{
    private readonly IApplicationDbContext _context;

    public GetMaintenanceOverviewQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<MaintenanceOverviewDto> Handle(GetMaintenanceOverviewQuery request, CancellationToken cancellationToken)
    {
        var workOrders = await ((IQueryable<WorkOrder>)_context.WorkOrders).AsNoTracking().ToListAsync(cancellationToken);

        var byStatus = Enum.GetValues<MaintenanceStatus>()
            .Select(status => new StatusCount(status.ToString(), workOrders.Count(w => w.Status == status)))
            .ToList();

        var overdueCount = workOrders.Count(w =>
            w.ScheduledDate < DateTime.UtcNow &&
            w.Status != MaintenanceStatus.Completed &&
            w.Status != MaintenanceStatus.Cancelled);

        var totalEstimatedCost = workOrders.Sum(w => w.EstimatedCost);
        var totalActualCost = workOrders.Where(w => w.ActualCost > 0).Sum(w => w.ActualCost);

        return new MaintenanceOverviewDto(workOrders.Count, byStatus, overdueCount, totalEstimatedCost, totalActualCost);
    }
}
