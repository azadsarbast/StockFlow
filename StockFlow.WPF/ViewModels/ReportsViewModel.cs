using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using StockFlow.Core.Entities;
using StockFlow.Infrastructure.Persistence;

namespace StockFlow.WPF.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly IDbContextFactory<StockFlowDbContext> _contextFactory;

    [ObservableProperty] private int _totalActiveProducts;
    [ObservableProperty] private decimal _totalUnitsInStock;
    [ObservableProperty] private decimal _totalCostValue;
    [ObservableProperty] private decimal _totalRetailValue;

    public ObservableCollection<Product> CurrentStockReport { get; } = [];

    public ReportsViewModel(IDbContextFactory<StockFlowDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var products = await context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.UnitOfMeasure)
            .Where(p => p.IsActive)
            .OrderBy(p => p.CurrentStock)
            .ToListAsync();

        TotalActiveProducts = products.Count;
        TotalUnitsInStock = products.Sum(p => p.CurrentStock);
        TotalCostValue = products.Sum(p => p.CurrentStock * p.CostPrice);
        TotalRetailValue = products.Sum(p => p.CurrentStock * p.SellingPrice);

        CurrentStockReport.Clear();
        foreach (var p in products) CurrentStockReport.Add(p);
    }
}