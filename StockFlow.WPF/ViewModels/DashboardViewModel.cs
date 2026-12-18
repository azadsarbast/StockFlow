using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using StockFlow.Core.Entities;
using StockFlow.Infrastructure.Persistence;

namespace StockFlow.WPF.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly IDbContextFactory<StockFlowDbContext> _contextFactory;

    [ObservableProperty] private int _totalProducts;
    [ObservableProperty] private int _totalCategories;
    [ObservableProperty] private int _totalSuppliers;
    [ObservableProperty] private int _lowStockCount;

    public ObservableCollection<Product> LowStockProducts { get; } = [];
    public ObservableCollection<StockMovement> RecentMovements { get; } = [];

    public DashboardViewModel(IDbContextFactory<StockFlowDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        TotalProducts = await context.Products.CountAsync(p => p.IsActive);
        TotalCategories = await context.Categories.CountAsync(c => c.IsActive);
        TotalSuppliers = await context.Suppliers.CountAsync(s => s.IsActive);

        var lowStock = await context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.UnitOfMeasure)
            .Where(p => p.IsActive && p.CurrentStock <= p.ReorderLevel)
            .OrderBy(p => p.CurrentStock)
            .Take(10)
            .ToListAsync();

        LowStockCount = lowStock.Count;
        LowStockProducts.Clear();
        foreach (var item in lowStock)
            LowStockProducts.Add(item);

        var movements = await context.StockMovements
            .AsNoTracking()
            .Include(m => m.Product)
            .OrderByDescending(m => m.MovementDate)
            .Take(10)
            .ToListAsync();

        RecentMovements.Clear();
        foreach (var m in movements)
            RecentMovements.Add(m);
    }
}