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
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string? Phone,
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
    private readonly ICurrentUserService _currentUser;

    public GetDriversQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<DriverListDto> Handle(GetDriversQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var query = _context.Drivers.AsNoTracking()
            .Where(d => d.OrganizationId == organizationId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(d => d.EmployeeNumber.Contains(term));
        }

        var (pageNumber, pageSize) = Pagination.Clamp(request.PageNumber, request.PageSize);

        var totalCount = await query.CountAsync(cancellationToken);

        var drivers = await query
            .OrderByDescending(d => d.CreatedAt)
            .ApplyPaging(pageNumber, pageSize)
            .ToListAsync(cancellationToken);

        return new DriverListDto(
            drivers.Select(d => new DriverDto(
                d.Id, d.EmployeeNumber,
                d.FirstName, d.LastName, d.FullName, d.Email, d.Phone,
                d.Status.ToString(),
                d.LicenseNumber, d.LicenseClass,
                d.LicenseExpiryDate, d.SafetyScore, d.TotalDeliveriesCompleted)).ToList(),
            totalCount, pageNumber, pageSize);
    }
}
