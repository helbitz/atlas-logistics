using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Maintenance.Queries.GetWorkOrders;

public record GetWorkOrdersQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? SearchTerm = null
) : IRequest<WorkOrderListDto>;

public record WorkOrderDto(
    long Id,
    string WorkOrderNumber,
    long VehicleId,
    string Status,
    string MaintenanceType,
    string Description,
    int Priority,
    DateTime ScheduledDate,
    decimal EstimatedCost
);

public record WorkOrderListDto(
    List<WorkOrderDto> Items,
    int TotalCount,
    int PageNumber,
    int PageSize
);

public class GetWorkOrdersQueryHandler : IRequestHandler<GetWorkOrdersQuery, WorkOrderListDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetWorkOrdersQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<WorkOrderListDto> Handle(GetWorkOrdersQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var query = _context.WorkOrders.AsNoTracking()
            .Where(w => w.OrganizationId == organizationId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(w => w.WorkOrderNumber.Contains(term) || w.MaintenanceType.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var (pageNumber, pageSize) = Pagination.Clamp(request.PageNumber, request.PageSize);

        var workOrders = await query
            .OrderByDescending(w => w.CreatedAt)
            .ApplyPaging(pageNumber, pageSize)
            .ToListAsync(cancellationToken);

        return new WorkOrderListDto(
            workOrders.Select(w => new WorkOrderDto(
                w.Id, w.WorkOrderNumber, w.VehicleId,
                w.Status.ToString(), w.MaintenanceType, w.Description,
                w.Priority, w.ScheduledDate, w.EstimatedCost)).ToList(),
            totalCount, pageNumber, pageSize);
    }
}
