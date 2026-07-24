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

    public GetWorkOrdersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<WorkOrderListDto> Handle(GetWorkOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.WorkOrders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(w => w.WorkOrderNumber.Contains(term) || w.MaintenanceType.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var workOrders = await query
            .OrderByDescending(w => w.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new WorkOrderListDto(
            workOrders.Select(w => new WorkOrderDto(
                w.Id, w.WorkOrderNumber, w.VehicleId,
                w.Status.ToString(), w.MaintenanceType, w.Description,
                w.Priority, w.ScheduledDate, w.EstimatedCost)).ToList(),
            totalCount, request.PageNumber, request.PageSize);
    }
}
