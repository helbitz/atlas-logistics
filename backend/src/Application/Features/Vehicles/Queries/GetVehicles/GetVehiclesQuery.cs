using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Vehicles.Queries.GetVehicles;

public record GetVehiclesQuery(int PageNumber = 1, int PageSize = 20, string? Search = null) : IRequest<PagedResult<VehicleDto>>;

public record VehicleDto(
    long Id,
    string LicensePlate,
    string Vin,
    string Make,
    string Model,
    int Year,
    string Type,
    string Status,
    decimal MaxWeightKg,
    double? CurrentLatitude,
    double? CurrentLongitude,
    DateTime? LastPositionUpdate
);

public class GetVehiclesQueryHandler : IRequestHandler<GetVehiclesQuery, PagedResult<VehicleDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetVehiclesQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<PagedResult<VehicleDto>> Handle(GetVehiclesQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var query = (System.Linq.IQueryable<Atlas.Domain.Entities.Fleet.Vehicle>)_context.Vehicles
            .AsNoTracking()
            .Where(v => v.OrganizationId == organizationId);
        
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.ToLower();
            query = query.Where(v => v.LicensePlate.ToLower().Contains(search) 
                || v.Make.ToLower().Contains(search) 
                || v.Model.ToLower().Contains(search));
        }

        var (pageNumber, pageSize) = Pagination.Clamp(request.PageNumber, request.PageSize);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(v => v.CreatedAt)
            .ApplyPaging(pageNumber, pageSize)
            .Select(v => new VehicleDto(
                v.Id, v.LicensePlate, v.Vin, v.Make, v.Model, v.Year,
                v.Type.ToString(), v.Status.ToString(), v.MaxWeightKg,
                v.CurrentLatitude, v.CurrentLongitude, v.LastPositionUpdate))
            .ToListAsync(cancellationToken);

        return new PagedResult<VehicleDto>(items, totalCount, pageNumber, pageSize);
    }
}
