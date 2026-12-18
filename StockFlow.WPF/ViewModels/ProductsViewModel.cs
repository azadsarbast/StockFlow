using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using StockFlow.Core.Entities;
using StockFlow.Infrastructure.Persistence;
using System.Collections.ObjectModel;
using System.Windows;
using System.Xml.Linq;

namespace StockFlow.WPF.ViewModels;

public partial class ProductsViewModel : ObservableObject
{
    private readonly IDbContextFactory<StockFlowDbContext> _contextFactory;

    public ObservableCollection<Product> Products { get; } = [];
    public ObservableCollection<Category> Categories { get; } = [];
    public ObservableCollection<UnitOfMeasure> Units { get; } = [];
    public ObservableCollection<Supplier> Suppliers { get; } = [];

    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private Product? _selectedProduct;

    // حقول نموذج الإضافة/التعديل
    [ObservableProperty] private int _editingId;
    [ObservableProperty] private string _sku = string.Empty;
    [ObservableProperty] private string? _barcode;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private decimal _costPrice;
    [ObservableProperty] private decimal _sellingPrice;
    [ObservableProperty] private decimal _reorderLevel;
    [ObservableProperty] private int _selectedCategoryId;
    [ObservableProperty] private int _selectedUnitId;
    [ObservableProperty] private int? _selectedSupplierId;

    public ProductsViewModel(IDbContextFactory<StockFlowDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var cats = await context.Categories.AsNoTracking().Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
        Categories.Clear();
        foreach (var c in cats) Categories.Add(c);

        var units = await context.UnitsOfMeasure.AsNoTracking().Where(u => u.IsActive).OrderBy(u => u.Name).ToListAsync();
        Units.Clear();
        foreach (var u in units) Units.Add(u);

        var sups = await context.Suppliers.AsNoTracking().Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();
        Suppliers.Clear();
        foreach (var s in sups) Suppliers.Add(s);

        await SearchAsync();
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var query = context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.UnitOfMeasure)
            .Include(p => p.Supplier)
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                p.SKU.Contains(term) ||
                (p.Barcode != null && p.Barcode.Contains(term)));
        }

        var list = await query.OrderBy(p => p.Name).ToListAsync();
        Products.Clear();
        foreach (var item in list) Products.Add(item);
    }

    partial void OnSelectedProductChanged(Product? value)
    {
        if (value is null) return;
        EditingId = value.Id;
        Sku = value.SKU;
        Barcode = value.Barcode;
        Name = value.Name;
        CostPrice = value.CostPrice;
        SellingPrice = value.SellingPrice;
        ReorderLevel = value.ReorderLevel;
        SelectedCategoryId = value.CategoryId;
        SelectedUnitId = value.UnitOfMeasureId;
        SelectedSupplierId = value.SupplierId;
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedProduct = null;
        EditingId = 0;
        Sku = string.Empty;
        Barcode = null;
        Name = string.Empty;
        CostPrice = 0;
        SellingPrice = 0;
        ReorderLevel = 0;
        SelectedCategoryId = Categories.FirstOrDefault()?.Id ?? 0;
        SelectedUnitId = Units.FirstOrDefault()?.Id ?? 0;
        SelectedSupplierId = null;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Sku) || string.IsNullOrWhiteSpace(Name) ||
            SelectedCategoryId == 0 || SelectedUnitId == 0)
        {
            MessageBox.Show("يرجى تعبئة الحقول المطلوبة: SKU، الاسم، الفئة، ووحدة القياس.", "تنبيه",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        await using var context = await _contextFactory.CreateDbContextAsync();

        var skuExists = await context.Products.AnyAsync(p => p.SKU == Sku.Trim() && p.Id != EditingId);
        if (skuExists)
        {
            MessageBox.Show($"الرمز '{Sku}' مستخدم مسبقاً لمنتج آخر.", "خطأ",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (EditingId == 0)
        {
            context.Products.Add(new Product
            {
                SKU = Sku.Trim(),
                Barcode = string.IsNullOrWhiteSpace(Barcode) ? null : Barcode.Trim(),
                Name = Name.Trim(),
                CostPrice = CostPrice,
                SellingPrice = SellingPrice,
                ReorderLevel = ReorderLevel,
                CategoryId = SelectedCategoryId,
                UnitOfMeasureId = SelectedUnitId,
                SupplierId = SelectedSupplierId,
                IsActive = true
            });
        }
        else
        {
            var existing = await context.Products.FirstOrDefaultAsync(p => p.Id == EditingId);
            if (existing is null) return;

            existing.SKU = Sku.Trim();
            existing.Barcode = string.IsNullOrWhiteSpace(Barcode) ? null : Barcode.Trim();
            existing.Name = Name.Trim();
            existing.CostPrice = CostPrice;
            existing.SellingPrice = SellingPrice;
            existing.ReorderLevel = ReorderLevel;
            existing.CategoryId = SelectedCategoryId;
            existing.UnitOfMeasureId = SelectedUnitId;
            existing.SupplierId = SelectedSupplierId;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await context.SaveChangesAsync();
        ClearForm();
        await SearchAsync();
    }

    [RelayCommand]
    private async Task DeactivateAsync()
    {
        if (SelectedProduct is null) return;

        var confirm = MessageBox.Show($"هل تريد تعطيل المنتج '{SelectedProduct.Name}'؟", "تأكيد",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;

        await using var context = await _contextFactory.CreateDbContextAsync();
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == SelectedProduct.Id);
        if (product is null) return;

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        ClearForm();
        await SearchAsync();
    }
}