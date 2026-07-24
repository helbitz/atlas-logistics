using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Deliveries.Queries.GetDeliveries;

public record GetDeliveriesQuery(int PageNumber = 1, int PageSize = 20, string? StatusFilter = null) : IRequest<PagedResult<DeliveryDto>>;

public record DeliveryDto(
    long Id,
    string TrackingNumber,
    string Status,
    DateTime ScheduledPickupDate,
    DateTime? ActualPickupDate,
    DateTime ScheduledDeliveryDate,
    int Priority,
    decimal TotalWeightKg,
    int TotalPackages,
    long CustomerId
);

public class GetDeliveriesQueryHandler : IRequestHandler<GetDeliveriesQuery, PagedResult<DeliveryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetDeliveriesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<DeliveryDto>> Handle(GetDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var query = (System.Linq.IQueryable<Atlas.Domain.Entities.Dispatch.Delivery>)_context.Deliveries.AsNoTracking();
        
        if (!string.IsNullOrWhiteSpace(request.StatusFilter))
            query = query.Where(d => d.Status.ToString() == request.StatusFilter);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(d => new DeliveryDto(
                d.Id, d.TrackingNumber, d.Status.ToString(),
                d.ScheduledPickupDate, d.ActualPickupDate,
                d.ScheduledDeliveryDate, d.Priority,
                d.TotalWeightKg, d.TotalPackages, d.CustomerId))
            .ToListAsync(cancellationToken);

        return new PagedResult<DeliveryDto>(items, totalCount, request.PageNumber, request.PageSize);
    }
}
