using StockFlow.Core.Enums;

namespace StockFlow.Core.Entities;

public class Product : BaseEntity
{
    public string SKU { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }

    public decimal CurrentStock { get; set; }
    public decimal ReorderLevel { get; set; }
    public bool IsActive { get; set; } = true;

    // لحماية التحديثات المتزامنة (Optimistic Concurrency)
    public byte[] RowVersion { get; set; } = [];

    // العلاقات
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int UnitOfMeasureId { get; set; }
    public UnitOfMeasure UnitOfMeasure { get; set; } = null!;

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public ICollection<StockMovement> StockMovements { get; set; } = [];

    // خاصية محسوبة (لا تُخزّن في قاعدة البيانات)
    public StockStatus StockStatus => CurrentStock switch
    {
        <= 0 => StockStatus.OutOfStock,
        var s when s <= ReorderLevel => StockStatus.LowStock,
        _ => StockStatus.InStock
    };
}