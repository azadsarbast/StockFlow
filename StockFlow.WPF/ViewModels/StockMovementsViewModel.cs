using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using StockFlow.Core.Entities;
using StockFlow.Core.Enums;
using StockFlow.Core.Exceptions;
using StockFlow.Core.Interfaces;
using StockFlow.Infrastructure.Persistence;

namespace StockFlow.WPF.ViewModels;

public partial class StockMovementsViewModel : ObservableObject
{
    private readonly IDbContextFactory<StockFlowDbContext> _contextFactory;
    private readonly IInventoryService _inventoryService;

    public ObservableCollection<Product> Products { get; } = [];
    public ObservableCollection<StockMovement> Movements { get; } = [];
    public Array MovementTypes { get; } = Enum.GetValues(typeof(MovementType));

    [ObservableProperty] private int _selectedProductId;
    [ObservableProperty] private MovementType _selectedMovementType = MovementType.Purchase;
    [ObservableProperty] private decimal _quantity;
    [ObservableProperty] private decimal? _unitCost;
    [ObservableProperty] private string? _referenceNumber;
    [ObservableProperty] private string? _notes;

    public StockMovementsViewModel(
        IDbContextFactory<StockFlowDbContext> contextFactory,
        IInventoryService inventoryService)
    {
        _contextFactory = contextFactory;
        _inventoryService = inventoryService;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var prods = await context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();

        Products.Clear();
        foreach (var p in prods) Products.Add(p);

        if (SelectedProductId == 0 && Products.Count > 0)
            SelectedProductId = Products[0].Id;

        var history = await context.StockMovements
            .AsNoTracking()
            .Include(m => m.Product)
            .OrderByDescending(m => m.MovementDate)
            .Take(100)
            .ToListAsync();

        Movements.Clear();
        foreach (var m in history) Movements.Add(m);
    }

    [RelayCommand]
    private async Task RecordMovementAsync()
    {
        if (SelectedProductId == 0)
        {
            MessageBox.Show("يرجى اختيار منتج أولاً.", "تنبيه",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            await _inventoryService.RecordMovementAsync(
                SelectedProductId,
                SelectedMovementType,
                Quantity,
                UnitCost,
                string.IsNullOrWhiteSpace(ReferenceNumber) ? null : ReferenceNumber.Trim(),
                string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim());

            Quantity = 0;
            UnitCost = null;
            ReferenceNumber = null;
            Notes = null;

            await LoadAsync();
            MessageBox.Show("تم تسجيل حركة المخزون وتحديث الرصيد بنجاح.", "نجاح",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, "تعذّر تنفيذ العملية",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"حدث خطأ غير متوقع: {ex.Message}", "خطأ",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}