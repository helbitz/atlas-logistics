using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Drivers.Queries.GetDrivers;

public record GetDriversQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? SearchTerm = null
) : IRequest<DriverListDto>;

public record DriverDto(
    long Id,
    string EmployeeNumber,
    string Status,
    string LicenseNumber,
    string LicenseClass,
    DateTime LicenseExpiryDate,
    decimal SafetyScore,
    int TotalDeliveriesCompleted
);

public record DriverListDto(
    List<DriverDto> Items,
    int TotalCount,
    int PageNumber,
    int PageSize
);

public class GetDriversQueryHandler : IRequestHandler<GetDriversQuery, DriverListDto>
{
    private readonly IApplicationDbContext _context;

    public GetDriversQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DriverListDto> Handle(GetDriversQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Drivers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(d => d.EmployeeNumber.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var drivers = await query
            .OrderByDescending(d => d.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new DriverListDto(
            drivers.Select(d => new DriverDto(
                d.Id, d.EmployeeNumber, d.Status.ToString(),
                d.LicenseNumber, d.LicenseClass,
                d.LicenseExpiryDate, d.SafetyScore, d.TotalDeliveriesCompleted)).ToList(),
            totalCount, request.PageNumber, request.PageSize);
    }
}
