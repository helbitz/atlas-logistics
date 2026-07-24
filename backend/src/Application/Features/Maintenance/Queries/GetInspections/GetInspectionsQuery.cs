using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Maintenance.Queries.GetInspections;

public record GetInspectionsQuery() : IRequest<List<InspectionDto>>;

public record InspectionDto(
    long Id,
    string InspectionNumber,
    long VehicleId,
    long DriverId,
    string InspectionType,
    bool Passed,
    DateTime InspectionDate,
    DateTime CreatedAt
);

public class GetInspectionsQueryHandler : IRequestHandler<GetInspectionsQuery, List<InspectionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetInspectionsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<InspectionDto>> Handle(GetInspectionsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Inspections.AsNoTracking()
            .Select(i => new InspectionDto(
                i.Id, i.InspectionNumber, i.VehicleId, i.DriverId, i.InspectionType,
                i.Passed, i.InspectionDate, i.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
