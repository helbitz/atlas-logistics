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
    private readonly ICurrentUserService _currentUser;

    public GetMaintenanceOverviewQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<MaintenanceOverviewDto> Handle(GetMaintenanceOverviewQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();
        var now = DateTime.UtcNow;

        var workOrders = _context.WorkOrders.AsNoTracking()
            .Where(w => w.OrganizationId == organizationId);

        var totalWorkOrders = await workOrders.CountAsync(cancellationToken);

        var statusCounts = await workOrders
            .GroupBy(w => w.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var overdueCount = await workOrders.CountAsync(w =>
            w.ScheduledDate < now &&
            w.Status != MaintenanceStatus.Completed &&
            w.Status != MaintenanceStatus.Cancelled, cancellationToken);

        // Server-side sums; an empty (or all-zero) set yields 0 rather than throwing.
        var totalEstimatedCost = await workOrders.SumAsync(w => w.EstimatedCost, cancellationToken);
        var totalActualCost = await workOrders
            .Where(w => w.ActualCost > 0)
            .SumAsync(w => w.ActualCost, cancellationToken);

        var byStatus = Enum.GetValues<MaintenanceStatus>()
            .Select(status => new StatusCount(status.ToString(), statusCounts.Where(s => s.Status == status).Sum(s => s.Count)))
            .ToList();

        return new MaintenanceOverviewDto(totalWorkOrders, byStatus, overdueCount, totalEstimatedCost, totalActualCost);
    }
}
