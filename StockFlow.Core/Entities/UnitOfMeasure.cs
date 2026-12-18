namespace StockFlow.Core.Entities;

public class UnitOfMeasure : BaseEntity
{
    public string Name { get; set; } = string.Empty;          // مثال: Kilogram, Piece
    public string Abbreviation { get; set; } = string.Empty;  // مثال: kg, pcs
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = [];
}