using Microsoft.EntityFrameworkCore;
using StockFlow.Core.Entities;

namespace StockFlow.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IDbContextFactory<StockFlowDbContext> contextFactory)
    {
        await using var context = await contextFactory.CreateDbContextAsync();

        // 1. وحدات القياس
        if (!await context.UnitsOfMeasure.AnyAsync())
        {
            context.UnitsOfMeasure.AddRange(
                new UnitOfMeasure { Name = "Piece", Abbreviation = "pcs" },
                new UnitOfMeasure { Name = "Box", Abbreviation = "box" },
                new UnitOfMeasure { Name = "Kilogram", Abbreviation = "kg" },
                new UnitOfMeasure { Name = "Liter", Abbreviation = "L" }
            );
        }

        // 2. فئة افتراضية
        if (!await context.Categories.AnyAsync())
        {
            context.Categories.Add(new Category
            {
                Name = "General",
                Description = "Default category",
                IsActive = true
            });
        }

        // 3. مورد افتراضي
        if (!await context.Suppliers.AnyAsync())
        {
            context.Suppliers.Add(new Supplier
            {
                Name = "Default Supplier",
                ContactPerson = "N/A",
                IsActive = true
            });
        }

        await context.SaveChangesAsync();
    }
}