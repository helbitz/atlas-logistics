using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Warehouse;

public class InventoryTransaction : BaseEntity
{
    public long ItemId { get; set; }
    public string TransactionType { get; set; } = string.Empty; // Inbound, Outbound, Transfer, Adjustment
    
    public int QuantityChange { get; set; }
    public int QuantityBefore { get; set; }
    public int QuantityAfter { get; set; }
    
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
}
