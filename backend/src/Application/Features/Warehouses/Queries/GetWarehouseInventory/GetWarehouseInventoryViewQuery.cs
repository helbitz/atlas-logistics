using MediatR;
using Atlas.Application.Features.Warehouses.Queries.GetWarehouseById;
using Atlas.Application.Interfaces;
using Atlas.Domain.Exceptions;

namespace Atlas.Application.Features.Warehouses.Queries.GetWarehouseInventory;

/// <summary>
/// Returns a warehouse together with its full inventory list, so the UI can show
/// "Inventory — &lt;Warehouse Name&gt;" for the specific warehouse the user opened.
/// </summary>
public record GetWarehouseInventoryViewQuery(long WarehouseId) : IRequest<WarehouseInventoryViewDto>;

public record WarehouseInventoryViewDto(
    WarehouseDetailDto Warehouse,
    List<InventoryItemDto> Items
);

public class GetWarehouseInventoryViewQueryHandler : IRequestHandler<GetWarehouseInventoryViewQuery, WarehouseInventoryViewDto>
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUser;

    public GetWarehouseInventoryViewQueryHandler(ISender mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    public async Task<WarehouseInventoryViewDto> Handle(GetWarehouseInventoryViewQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        // Both child queries resolve the caller's organization themselves; the check here
        // keeps this composition safe even if one of them is ever relaxed.
        var warehouse = await _mediator.Send(new GetWarehouseByIdQuery(request.WarehouseId), cancellationToken);

        if (warehouse.OrganizationId != organizationId)
            throw new NotFoundException("Warehouse", request.WarehouseId);

        var items = await _mediator.Send(new GetWarehouseInventoryQuery(request.WarehouseId), cancellationToken);
        return new WarehouseInventoryViewDto(warehouse, items);
    }
}
