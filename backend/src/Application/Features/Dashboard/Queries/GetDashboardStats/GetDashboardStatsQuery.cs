using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Dashboard.Queries.GetDashboardStats;

public record GetDashboardStatsQuery : IRequest<DashboardStatsDto>;

public record DashboardStatsDto(
    long TotalVehicles,
    long ActiveVehicles,
    long TotalDrivers,
    long AvailableDrivers,
    long PendingDeliveries,
    long InTransitDeliveries,
    long CompletedDeliveriesToday,
    long OverdueMaintenance,
    double AverageDeliveryTimeHours,
    double OnTimeDeliveryRate
);

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetDashboardStatsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();
        var now = DateTime.UtcNow;
        var today = now.Date;

        long totalVehicles = await _context.Vehicles.AsNoTracking()
            .CountAsync(v => v.OrganizationId == organizationId, cancellationToken);
        long activeVehicles = await _context.Vehicles.AsNoTracking()
            .CountAsync(v => v.OrganizationId == organizationId && v.Status == Atlas.Domain.Enums.VehicleStatus.Active, cancellationToken);
        long totalDrivers = await _context.Drivers.AsNoTracking()
            .CountAsync(d => d.OrganizationId == organizationId, cancellationToken);
        long availableDrivers = await _context.Drivers.AsNoTracking()
            .CountAsync(d => d.OrganizationId == organizationId && d.Status == Atlas.Domain.Enums.DriverStatus.Available, cancellationToken);
        long pendingDeliveries = await _context.Deliveries.AsNoTracking()
            .CountAsync(d => d.OrganizationId == organizationId && d.Status == Atlas.Domain.Enums.DeliveryStatus.Pending, cancellationToken);
        long inTransitDeliveries = await _context.Deliveries.AsNoTracking()
            .CountAsync(d => d.OrganizationId == organizationId && d.Status == Atlas.Domain.Enums.DeliveryStatus.InTransit, cancellationToken);
        long completedToday = await _context.Deliveries.AsNoTracking()
            .CountAsync(d => d.OrganizationId == organizationId &&
                             d.Status == Atlas.Domain.Enums.DeliveryStatus.Delivered &&
                             d.ActualDeliveryDate >= today, cancellationToken);
        long overdueMaintenance = await _context.WorkOrders.AsNoTracking()
            .CountAsync(w => w.OrganizationId == organizationId &&
                             w.ScheduledDate < now &&
                             w.Status != Atlas.Domain.Enums.MaintenanceStatus.Completed &&
                             w.Status != Atlas.Domain.Enums.MaintenanceStatus.Cancelled, cancellationToken);

        // Completed deliveries that have both timestamps, scoped to this organization.
        var completedQuery = _context.Deliveries.AsNoTracking()
            .Where(d => d.OrganizationId == organizationId &&
                        d.Status == Atlas.Domain.Enums.DeliveryStatus.Delivered &&
                        d.ActualPickupDate != null && d.ActualDeliveryDate != null);

        long completedCount = await completedQuery.CountAsync(cancellationToken);

        // Average delivery time (hours). Only the two timestamps are projected out of the
        // database (no table materialisation); the interval arithmetic is client-side
        // because TimeSpan translation is provider dependent. Empty set yields 0.
        var completedIntervals = await completedQuery
            .Select(d => new { d.ActualPickupDate, d.ActualDeliveryDate })
            .ToListAsync(cancellationToken);

        double averageDeliveryTimeHours = completedIntervals.Count == 0
            ? 0.0
            : completedIntervals.Average(d =>
                ((DateTime)d.ActualDeliveryDate! - (DateTime)d.ActualPickupDate!).TotalHours);

        // On-time delivery rate: completed deliveries whose actual delivery was on/before scheduled.
        long onTimeCount = completedCount == 0
            ? 0L
            : await completedQuery.CountAsync(d => d.ActualDeliveryDate <= d.ScheduledDeliveryDate, cancellationToken);

        double onTimeDeliveryRate = completedCount == 0
            ? 0.0
            : (double)onTimeCount / completedCount;

        return new DashboardStatsDto(
            totalVehicles, activeVehicles, totalDrivers, availableDrivers,
            pendingDeliveries, inTransitDeliveries, completedToday, overdueMaintenance,
            Math.Round(averageDeliveryTimeHours, 2), Math.Round(onTimeDeliveryRate, 4)
        );
    }
}
