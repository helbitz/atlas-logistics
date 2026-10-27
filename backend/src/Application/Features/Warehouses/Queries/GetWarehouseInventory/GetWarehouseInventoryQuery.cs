using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Exceptions;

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
    private readonly ICurrentUserService _currentUser;

    public GetWarehouseInventoryQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<List<InventoryItemDto>> Handle(GetWarehouseInventoryQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        // InventoryItem carries no OrganizationId column and has no Warehouse navigation,
        // so tenancy is enforced through the warehouse that owns the rows: verify the
        // warehouse belongs to the caller first, then read its items.
        var inOrganization = await _context.Warehouses.AsNoTracking()
            .AnyAsync(w => w.Id == request.WarehouseId && w.OrganizationId == organizationId, cancellationToken);

        if (!inOrganization)
            throw new NotFoundException("Warehouse", request.WarehouseId);

        return await _context.InventoryItems.AsNoTracking()
            .Where(i => i.WarehouseId == request.WarehouseId)
            .Select(i => new InventoryItemDto(
                i.Id, i.Sku, i.Name, i.QuantityOnHand, i.WeightKg, i.UpdatedAt ?? i.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
