using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Maintenance.Queries.GetInspections;

/// <summary>
/// Inspections used to be an unbounded, unscoped list: every organization saw every
/// other organization's inspections and the whole table came back in one round trip.
/// Paging is clamped by <see cref="Pagination"/> and defaults to page 1 / 20 rows,
/// the same window the work-order list uses.
/// </summary>
public record GetInspectionsQuery(
    int? PageNumber = null,
    int? PageSize = null
) : IRequest<PagedResult<InspectionDto>>;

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

public class GetInspectionsQueryHandler : IRequestHandler<GetInspectionsQuery, PagedResult<InspectionDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetInspectionsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<InspectionDto>> Handle(GetInspectionsQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        // Inspection rows carry their own OrganizationId (set from the vehicle's
        // organization on write), so scoping on the column is both tenant-correct
        // and cheaper than joining through Vehicles.
        var query = _context.Inspections.AsNoTracking()
            .Where(i => i.OrganizationId == organizationId);

        var totalCount = await query.CountAsync(cancellationToken);

        var (pageNumber, pageSize) = Pagination.Clamp(request.PageNumber, request.PageSize);

        var items = await query
            .OrderByDescending(i => i.CreatedAt)
            .ApplyPaging(pageNumber, pageSize)
            .Select(i => new InspectionDto(
                i.Id, i.InspectionNumber, i.VehicleId, i.DriverId, i.InspectionType,
                i.Passed, i.InspectionDate, i.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResult<InspectionDto>(items, totalCount, pageNumber, pageSize);
    }
}
