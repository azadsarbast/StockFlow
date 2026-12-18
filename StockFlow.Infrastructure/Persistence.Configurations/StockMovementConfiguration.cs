using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Core.Entities;

namespace StockFlow.Infrastructure.Persistence.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.Property(m => m.Quantity).HasPrecision(18, 3);
        builder.Property(m => m.BalanceAfter).HasPrecision(18, 3);
        builder.Property(m => m.UnitCost).HasPrecision(18, 2);
        builder.Property(m => m.ReferenceNumber).HasMaxLength(100);
        builder.Property(m => m.Notes).HasMaxLength(500);

        builder.HasIndex(m => new { m.ProductId, m.MovementDate });

        builder.HasOne(m => m.Product)
               .WithMany(p => p.StockMovements)
               .HasForeignKey(m => m.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}