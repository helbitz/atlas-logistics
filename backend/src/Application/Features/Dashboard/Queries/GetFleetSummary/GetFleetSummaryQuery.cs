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

    public GetFleetSummaryQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<FleetSummaryDto> Handle(GetFleetSummaryQuery request, CancellationToken cancellationToken)
    {
        var vehicles = await ((IQueryable<Vehicle>)_context.Vehicles).AsNoTracking().ToListAsync(cancellationToken);

        var byStatus = Enum.GetValues<VehicleStatus>()
            .Select(status => new StatusCount(status.ToString(), vehicles.Count(v => v.Status == status)))
            .ToList();

        var byType = Enum.GetValues<VehicleType>()
            .Select(type => new TypeCount(type.ToString(), vehicles.Count(v => v.Type == type)))
            .ToList();

        return new FleetSummaryDto(vehicles.Count, byStatus, byType);
    }
}
