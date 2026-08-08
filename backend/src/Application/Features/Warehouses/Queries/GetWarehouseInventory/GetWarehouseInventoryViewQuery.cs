using MediatR;
using Atlas.Application.Features.Warehouses.Queries.GetWarehouseById;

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

    public GetWarehouseInventoryViewQueryHandler(ISender mediator) => _mediator = mediator;

    public async Task<WarehouseInventoryViewDto> Handle(GetWarehouseInventoryViewQuery request, CancellationToken cancellationToken)
    {
        var warehouse = await _mediator.Send(new GetWarehouseByIdQuery(request.WarehouseId), cancellationToken);
        var items = await _mediator.Send(new GetWarehouseInventoryQuery(request.WarehouseId), cancellationToken);
        return new WarehouseInventoryViewDto(warehouse, items);
    }
}
