using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Fleet;
using Atlas.Domain.Enums;

namespace Atlas.Application.Features.Dashboard.Queries.GetFleetSummary;

public record GetFleetSummaryQuery : IRequest<FleetSummaryDto>;

public record FleetSummaryDto(
    int TotalVehicles,
    List<StatusCount> ByStatus,
    List<TypeCount> ByType
);

public record StatusCount(string Status, int Count);
public record TypeCount(string Type, int Count);

public class GetFleetSummaryQueryHandler : IRequestHandler<GetFleetSummaryQuery, FleetSummaryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetFleetSummaryQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<FleetSummaryDto> Handle(GetFleetSummaryQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var vehicles = _context.Vehicles.AsNoTracking()
            .Where(v => v.OrganizationId == organizationId);

        var totalVehicles = await vehicles.CountAsync(cancellationToken);

        var statusCounts = await vehicles
            .GroupBy(v => v.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var typeCounts = await vehicles
            .GroupBy(v => v.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var byStatus = Enum.GetValues<VehicleStatus>()
            .Select(status => new StatusCount(status.ToString(), statusCounts.Where(s => s.Status == status).Sum(s => s.Count)))
            .ToList();

        var byType = Enum.GetValues<VehicleType>()
            .Select(type => new TypeCount(type.ToString(), typeCounts.Where(t => t.Type == type).Sum(t => t.Count)))
            .ToList();

        return new FleetSummaryDto(totalVehicles, byStatus, byType);
    }
}
