using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Warehouses.Queries.GetWarehouseById;

public record GetWarehouseByIdQuery(long Id) : IRequest<WarehouseDetailDto>;

public record WarehouseDetailDto(
    long Id,
    string Name,
    string Code,
    string StreetAddress,
    string City,
    string StateProvince,
    string PostalCode,
    double Latitude,
    double Longitude,
    decimal TotalSquareMeters,
    int DockCount,
    string? ContactPhone,
    string? ManagerName,
    bool IsActive,
    long OrganizationId
);

public class GetWarehouseByIdQueryHandler : IRequestHandler<GetWarehouseByIdQuery, WarehouseDetailDto>
{
    private readonly IApplicationDbContext _context;

    public GetWarehouseByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<WarehouseDetailDto> Handle(GetWarehouseByIdQuery request, CancellationToken cancellationToken)
    {
        var warehouse = await _context.Warehouses.AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken);

        if (warehouse == null)
            throw new Atlas.Domain.Exceptions.NotFoundException("Warehouse", request.Id);

        return new WarehouseDetailDto(
            warehouse.Id, warehouse.Name, warehouse.Code,
            warehouse.StreetAddress, warehouse.City, warehouse.StateProvince,
            warehouse.PostalCode, warehouse.Latitude, warehouse.Longitude,
            warehouse.TotalSquareMeters, warehouse.DockCount,
            warehouse.ContactPhone, warehouse.ManagerName,
            warehouse.IsActive, warehouse.OrganizationId);
    }
}
