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

    public GetDashboardStatsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;

        long totalVehicles = await ((System.Linq.IQueryable<Atlas.Domain.Entities.Fleet.Vehicle>)_context.Vehicles).CountAsync(cancellationToken);
        long activeVehicles = await _context.Vehicles.Where(v => v.Status == Atlas.Domain.Enums.VehicleStatus.Active).CountAsync(cancellationToken);
        long totalDrivers = await ((System.Linq.IQueryable<Atlas.Domain.Entities.Fleet.DriverProfile>)_context.Drivers).CountAsync(cancellationToken);
        long availableDrivers = await _context.Drivers.Where(d => d.Status == Atlas.Domain.Enums.DriverStatus.Available).CountAsync(cancellationToken);
        long pendingDeliveries = await _context.Deliveries.Where(d => d.Status == Atlas.Domain.Enums.DeliveryStatus.Pending).CountAsync(cancellationToken);
        long inTransitDeliveries = await _context.Deliveries.Where(d => d.Status == Atlas.Domain.Enums.DeliveryStatus.InTransit).CountAsync(cancellationToken);
        long completedToday = await _context.Deliveries.Where(
            d => d.Status == Atlas.Domain.Enums.DeliveryStatus.Delivered && 
                 d.ActualDeliveryDate >= today).CountAsync(cancellationToken);
        long overdueMaintenance = await _context.WorkOrders.Where(
            w => w.ScheduledDate < DateTime.UtcNow && 
                 w.Status != Atlas.Domain.Enums.MaintenanceStatus.Completed &&
                 w.Status != Atlas.Domain.Enums.MaintenanceStatus.Cancelled).CountAsync(cancellationToken);

        return new DashboardStatsDto(
            totalVehicles, activeVehicles, totalDrivers, availableDrivers,
            pendingDeliveries, inTransitDeliveries, completedToday, overdueMaintenance,
            0.0, 0.0
        );
    }
}
