using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using StockFlow.Core.Entities;
using StockFlow.Infrastructure.Persistence;
using System.Collections.ObjectModel;
using System.Windows;
using System.Xml.Linq;

namespace StockFlow.WPF.ViewModels;

public partial class CategoriesViewModel : ObservableObject
{
    private readonly IDbContextFactory<StockFlowDbContext> _contextFactory;

    public ObservableCollection<Category> Categories { get; } = [];
    public ObservableCollection<Category> ParentCategories { get; } = [];

    [ObservableProperty] private Category? _selectedCategory;
    [ObservableProperty] private int _editingId;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string? _description;
    [ObservableProperty] private int? _selectedParentId;

    public CategoriesViewModel(IDbContextFactory<StockFlowDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var list = await context.Categories
            .AsNoTracking()
            .Include(c => c.ParentCategory)
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();

        Categories.Clear();
        ParentCategories.Clear();
        foreach (var c in list)
        {
            Categories.Add(c);
            ParentCategories.Add(c);
        }
    }

    partial void OnSelectedCategoryChanged(Category? value)
    {
        if (value is null) return;
        EditingId = value.Id;
        Name = value.Name;
        Description = value.Description;
        SelectedParentId = value.ParentCategoryId;
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedCategory = null;
        EditingId = 0;
        Name = string.Empty;
        Description = null;
        SelectedParentId = null;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            MessageBox.Show("يرجى إدخال اسم الفئة.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (EditingId != 0 && SelectedParentId == EditingId)
        {
            MessageBox.Show("لا يمكن أن تكون الفئة أباً لنفسها.", "خطأ", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        await using var context = await _contextFactory.CreateDbContextAsync();

        if (EditingId == 0)
        {
            context.Categories.Add(new Category
            {
                Name = Name.Trim(),
                Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
                ParentCategoryId = SelectedParentId,
                IsActive = true
            });
        }
        else
        {
            var existing = await context.Categories.FirstOrDefaultAsync(c => c.Id == EditingId);
            if (existing is null) return;

            existing.Name = Name.Trim();
            existing.Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();
            existing.ParentCategoryId = SelectedParentId;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await context.SaveChangesAsync();
        ClearForm();
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeactivateAsync()
    {
        if (SelectedCategory is null) return;

        await using var context = await _contextFactory.CreateDbContextAsync();

        var activeProducts = await context.Products
            .AsNoTracking()
            .AnyAsync(p => p.CategoryId == SelectedCategory.Id && p.IsActive);

        var activeSubcategories = await context.Categories
            .AsNoTracking()
            .AnyAsync(c => c.ParentCategoryId == SelectedCategory.Id && c.IsActive);

        if (activeProducts || activeSubcategories)
        {
            var message = "لا يمكن تعطيل هذه الفئة لأنها تحتوي على:\n";
            if (activeProducts) message += "• منتجات نشطة\n";
            if (activeSubcategories) message += "• فئات فرعية نشطة\n";
            MessageBox.Show(message.TrimEnd(), "تحذير", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var confirm = MessageBox.Show($"هل تريد تعطيل الفئة '{SelectedCategory.Name}'؟", "تأكيد",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;

        var category = await context.Categories.FirstOrDefaultAsync(c => c.Id == SelectedCategory.Id);
        if (category is null) return;

        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        ClearForm();
        await LoadAsync();
    }
}