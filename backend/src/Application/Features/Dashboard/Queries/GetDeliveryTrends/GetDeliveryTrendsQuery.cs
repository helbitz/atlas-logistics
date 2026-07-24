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

    public GetDeliveryTrendsQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<DeliveryTrendDto>> Handle(GetDeliveryTrendsQuery request, CancellationToken cancellationToken)
    {
        var startDate = DateTime.UtcNow.AddDays(-request.Days);
        var deliveries = await ((IQueryable<Delivery>)_context.Deliveries).AsNoTracking()
            .Where(d => d.CreatedAt >= startDate)
            .ToListAsync(cancellationToken);

        return Enumerable.Range(0, request.Days).Select(i =>
        {
            var date = startDate.AddDays(i).Date;
            return new DeliveryTrendDto(
                date.ToString("yyyy-MM-dd"),
                deliveries.Count(d => d.CreatedAt.Date == date && d.Status == DeliveryStatus.Pending),
                deliveries.Count(d => d.CreatedAt.Date == date && d.Status == DeliveryStatus.InTransit),
                deliveries.Count(d => d.CreatedAt.Date == date && d.Status == DeliveryStatus.Delivered),
                deliveries.Count(d => d.CreatedAt.Date == date && d.Status == DeliveryStatus.Cancelled)
            );
        }).ToList();
    }
}
