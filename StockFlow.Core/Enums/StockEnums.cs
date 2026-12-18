namespace StockFlow.Core.Enums;

public enum MovementType
{
    OpeningBalance = 1,
    Purchase = 2,
    Sale = 3,
    PurchaseReturn = 4,
    SalesReturn = 5,
    Adjustment = 6
}

public enum StockStatus
{
    InStock = 1,
    LowStock = 2,
    OutOfStock = 3
}