using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockFlow.Core.Entities;

namespace StockFlow.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.SKU).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Barcode).HasMaxLength(100);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);

        builder.Property(p => p.CostPrice).HasPrecision(18, 2);
        builder.Property(p => p.SellingPrice).HasPrecision(18, 2);
        builder.Property(p => p.CurrentStock).HasPrecision(18, 3);
        builder.Property(p => p.ReorderLevel).HasPrecision(18, 3);

        // Optimistic Concurrency
        builder.Property(p => p.RowVersion).IsRowVersion();

        // تجاهل الخاصية المحسوبة لأنها لا تُخزّن في قاعدة البيانات
        builder.Ignore(p => p.StockStatus);

        // فهارس فريدة
        builder.HasIndex(p => p.SKU).IsUnique();
        builder.HasIndex(p => p.Barcode).IsUnique().HasFilter("[Barcode] IS NOT NULL");

        // قيود التحقق (Check Constraints)
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Products_CurrentStock", "[CurrentStock] >= 0");
            t.HasCheckConstraint("CK_Products_ReorderLevel", "[ReorderLevel] >= 0");
            t.HasCheckConstraint("CK_Products_CostPrice", "[CostPrice] >= 0");
            t.HasCheckConstraint("CK_Products_SellingPrice", "[SellingPrice] >= 0");
        });

        // علاقات مع Restrict لمنع الحذف العشوائي
        builder.HasOne(p => p.Category)
               .WithMany(c => c.Products)
               .HasForeignKey(p => p.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.UnitOfMeasure)
               .WithMany(u => u.Products)
               .HasForeignKey(p => p.UnitOfMeasureId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Supplier)
               .WithMany(s => s.Products)
               .HasForeignKey(p => p.SupplierId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}