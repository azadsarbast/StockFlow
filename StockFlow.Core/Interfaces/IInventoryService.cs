using StockFlow.Core.Entities;
using StockFlow.Core.Enums;

namespace StockFlow.Core.Interfaces;

public interface IInventoryService
{
    Task<StockMovement> RecordMovementAsync(
        int productId,
        MovementType movementType,
        decimal quantity,
        decimal? unitCost = null,
        string? referenceNumber = null,
        string? notes = null,
        CancellationToken cancellationToken = default);
}