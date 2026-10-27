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
    private readonly ICurrentUserService _currentUser;

    public GetDeliveriesQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<DeliveryDto>> Handle(GetDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var query = _context.Deliveries.AsNoTracking()
            .Where(d => d.OrganizationId == organizationId);

        if (!string.IsNullOrWhiteSpace(request.StatusFilter))
            query = query.Where(d => d.Status.ToString() == request.StatusFilter);

        var (pageNumber, pageSize) = Pagination.Clamp(request.PageNumber, request.PageSize);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(d => d.CreatedAt)
            .ApplyPaging(pageNumber, pageSize)
            .Select(d => new DeliveryDto(
                d.Id, d.TrackingNumber, d.Status.ToString(),
                d.ScheduledPickupDate, d.ActualPickupDate,
                d.ScheduledDeliveryDate, d.Priority,
                d.TotalWeightKg, d.TotalPackages, d.CustomerId))
            .ToListAsync(cancellationToken);

        return new PagedResult<DeliveryDto>(items, totalCount, pageNumber, pageSize);
    }
}
