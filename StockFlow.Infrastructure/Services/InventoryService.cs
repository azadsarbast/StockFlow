using Microsoft.EntityFrameworkCore;
using StockFlow.Core.Entities;
using StockFlow.Core.Enums;
using StockFlow.Core.Exceptions;
using StockFlow.Core.Interfaces;
using StockFlow.Infrastructure.Persistence;

namespace StockFlow.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly IDbContextFactory<StockFlowDbContext> _contextFactory;

    public InventoryService(IDbContextFactory<StockFlowDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<StockMovement> RecordMovementAsync(
        int productId,
        MovementType movementType,
        decimal quantity,
        decimal? unitCost = null,
        string? referenceNumber = null,
        string? notes = null,
        CancellationToken cancellationToken = default)
    {
        if (movementType == MovementType.Adjustment && quantity == 0)
            throw new DomainException("كمية التسوية الجردية لا يمكن أن تكون صفراً.");

        if (movementType != MovementType.Adjustment && quantity <= 0)
            throw new DomainException("يجب أن تكون الكمية أكبر من صفر.");

        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var product = await context.Products
                .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive, cancellationToken)
                ?? throw new DomainException("المنتج غير موجود أو غير نشط.");

            decimal delta = movementType switch
            {
                MovementType.OpeningBalance => quantity,
                MovementType.Purchase => quantity,
                MovementType.SalesReturn => quantity,
                MovementType.Sale => -quantity,
                MovementType.PurchaseReturn => -quantity,
                MovementType.Adjustment => quantity,
                _ => throw new DomainException("نوع الحركة غير معروف.")
            };

            decimal newBalance = product.CurrentStock + delta;

            if (newBalance < 0)
                throw new InsufficientStockException(product.Name, product.CurrentStock, Math.Abs(delta));

            product.CurrentStock = newBalance;
            product.UpdatedAt = DateTime.UtcNow;

            var movement = new StockMovement
            {
                ProductId = product.Id,
                MovementType = movementType,
                Quantity = quantity,
                BalanceAfter = newBalance,
                UnitCost = unitCost ?? product.CostPrice,
                ReferenceNumber = referenceNumber,
                Notes = notes,
                MovementDate = DateTime.UtcNow
            };

            context.StockMovements.Add(movement);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return movement;
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new DomainException("تم تعديل رصيد هذا المنتج من قبل عملية أخرى في نفس اللحظة. يرجى تحديث البيانات والمحاولة مجدداً.");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}