using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Warehouses.Queries.GetWarehouses;

public record GetWarehousesQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? SearchTerm = null
) : IRequest<WarehouseListDto>;

public record WarehouseDto(
    long Id,
    string Name,
    string Code,
    string City,
    string StateProvince,
    bool IsActive,
    decimal TotalSquareMeters,
    int DockCount
);

public record WarehouseListDto(
    List<WarehouseDto> Items,
    int TotalCount,
    int PageNumber,
    int PageSize
);

public class GetWarehousesQueryHandler : IRequestHandler<GetWarehousesQuery, WarehouseListDto>
{
    private readonly IApplicationDbContext _context;

    public GetWarehousesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<WarehouseListDto> Handle(GetWarehousesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Warehouses.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(w => w.Name.Contains(term) || w.Code.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var warehouses = await query
            .OrderByDescending(w => w.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new WarehouseListDto(
            warehouses.Select(w => new WarehouseDto(
                w.Id, w.Name, w.Code, w.City, w.StateProvince,
                w.IsActive, w.TotalSquareMeters, w.DockCount)).ToList(),
            totalCount, request.PageNumber, request.PageSize);
    }
}
