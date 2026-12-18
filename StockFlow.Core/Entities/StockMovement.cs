using StockFlow.Core.Enums;

namespace StockFlow.Core.Entities;

public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public MovementType MovementType { get; set; }

    // الكمية المسجلة (دائماً موجبة، ما عدا التسوية فقد تكون سالبة أو موجبة)
    public decimal Quantity { get; set; }

    // الرصيد بعد الحركة لتسهيل التدقيق والتقارير
    public decimal BalanceAfter { get; set; }

    // لقطة لسعر التكلفة وقت الحركة
    public decimal UnitCost { get; set; }

    public string? ReferenceNumber { get; set; }  // رقم فاتورة أو مستند اختياري
    public string? Notes { get; set; }
    public DateTime MovementDate { get; set; } = DateTime.UtcNow;
}