using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Entities.Dispatch;
using Atlas.Domain.Enums;

namespace Atlas.Application.Features.Dashboard.Queries.GetDeliveryTrends;

public record GetDeliveryTrendsQuery(int Days = 30) : IRequest<List<DeliveryTrendDto>>;

public record DeliveryTrendDto(
    string Date,
    int Pending,
    int InTransit,
    int Completed,
    int Cancelled
);

public class GetDeliveryTrendsQueryHandler : IRequestHandler<GetDeliveryTrendsQuery, List<DeliveryTrendDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetDeliveryTrendsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<DeliveryTrendDto>> Handle(GetDeliveryTrendsQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var days = Math.Clamp(request.Days, 1, 365);
        // Window of `days` buckets ending with today (today included).
        var startDate = DateTime.UtcNow.Date.AddDays(-(days - 1));

        var deliveries = await _context.Deliveries.AsNoTracking()
            .Where(d => d.OrganizationId == organizationId && d.CreatedAt >= startDate)
            .Select(d => new { d.Status, d.CreatedAt, d.ActualDeliveryDate })
            .ToListAsync(cancellationToken);

        // Delivered consignments are counted on their actual delivery day; the rest keep
        // their creation day (ActualDeliveryDate is null for them).
        var byDay = deliveries.ToLookup(d => (d.ActualDeliveryDate ?? d.CreatedAt).Date);

        return Enumerable.Range(0, days).Select(offset =>
        {
            var date = startDate.AddDays(offset);
            var dayDeliveries = byDay[date];
            return new DeliveryTrendDto(
                date.ToString("yyyy-MM-dd"),
                dayDeliveries.Count(d => d.Status == DeliveryStatus.Pending),
                dayDeliveries.Count(d => d.Status == DeliveryStatus.InTransit),
                dayDeliveries.Count(d => d.Status == DeliveryStatus.Delivered),
                dayDeliveries.Count(d => d.Status == DeliveryStatus.Cancelled)
            );
        }).ToList();
    }
}
