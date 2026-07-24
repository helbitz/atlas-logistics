using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Warehouses.Queries.GetWarehouseInventory;

public record GetWarehouseInventoryQuery(long WarehouseId) : IRequest<List<InventoryItemDto>>;

public record InventoryItemDto(
    long Id,
    string Sku,
    string Name,
    int QuantityOnHand,
    decimal WeightKg,
    DateTime UpdatedAt
);

public class GetWarehouseInventoryQueryHandler : IRequestHandler<GetWarehouseInventoryQuery, List<InventoryItemDto>>
{
    private readonly IApplicationDbContext _context;

    public GetWarehouseInventoryQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<InventoryItemDto>> Handle(GetWarehouseInventoryQuery request, CancellationToken cancellationToken)
    {
        return await _context.InventoryItems.AsNoTracking()
            .Where(i => i.WarehouseId == request.WarehouseId)
            .Select(i => new InventoryItemDto(
                i.Id, i.Sku, i.Name, i.QuantityOnHand, i.WeightKg, i.UpdatedAt ?? i.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
