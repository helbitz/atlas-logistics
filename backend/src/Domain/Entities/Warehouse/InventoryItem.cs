using Atlas.Domain.Entities.Common;

namespace Atlas.Domain.Entities.Warehouse;

public class InventoryItem : SoftDeleteEntity
{
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    
    // Dimensions & Weight
    public decimal LengthCm { get; set; }
    public decimal WidthCm { get; set; }
    public decimal HeightCm { get; set; }
    public decimal WeightKg { get; set; }
    
    // Stock
    public int QuantityOnHand { get; set; }
    public int ReorderLevel { get; set; }
    public string? UnitOfMeasure { get; set; } = "Each";
    
    public long WarehouseId { get; set; }
}
