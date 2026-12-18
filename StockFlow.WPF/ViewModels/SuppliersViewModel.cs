using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using StockFlow.Core.Entities;
using StockFlow.Infrastructure.Persistence;
using System.Collections.ObjectModel;
using System.Net;
using System.Windows;
using System.Xml.Linq;

namespace StockFlow.WPF.ViewModels;

public partial class SuppliersViewModel : ObservableObject
{
    private readonly IDbContextFactory<StockFlowDbContext> _contextFactory;

    public ObservableCollection<Supplier> Suppliers { get; } = [];

    [ObservableProperty] private Supplier? _selectedSupplier;
    [ObservableProperty] private int _editingId;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string? _contactPerson;
    [ObservableProperty] private string? _phone;
    [ObservableProperty] private string? _email;
    [ObservableProperty] private string? _address;

    public SuppliersViewModel(IDbContextFactory<StockFlowDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var list = await context.Suppliers
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();

        Suppliers.Clear();
        foreach (var s in list) Suppliers.Add(s);
    }

    partial void OnSelectedSupplierChanged(Supplier? value)
    {
        if (value is null) return;
        EditingId = value.Id;
        Name = value.Name;
        ContactPerson = value.ContactPerson;
        Phone = value.Phone;
        Email = value.Email;
        Address = value.Address;
    }

    [RelayCommand]
    private void ClearForm()
    {
        SelectedSupplier = null;
        EditingId = 0;
        Name = string.Empty;
        ContactPerson = null;
        Phone = null;
        Email = null;
        Address = null;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            MessageBox.Show("يرجى إدخال اسم المورد.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        await using var context = await _contextFactory.CreateDbContextAsync();

        if (EditingId == 0)
        {
            context.Suppliers.Add(new Supplier
            {
                Name = Name.Trim(),
                ContactPerson = ContactPerson?.Trim(),
                Phone = Phone?.Trim(),
                Email = Email?.Trim(),
                Address = Address?.Trim(),
                IsActive = true
            });
        }
        else
        {
            var existing = await context.Suppliers.FirstOrDefaultAsync(s => s.Id == EditingId);
            if (existing is null) return;

            existing.Name = Name.Trim();
            existing.ContactPerson = ContactPerson?.Trim();
            existing.Phone = Phone?.Trim();
            existing.Email = Email?.Trim();
            existing.Address = Address?.Trim();
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await context.SaveChangesAsync();
        ClearForm();
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeactivateAsync()
    {
        if (SelectedSupplier is null) return;

        await using var context = await _contextFactory.CreateDbContextAsync();

        var activeProducts = await context.Products
            .AsNoTracking()
            .AnyAsync(p => p.SupplierId == SelectedSupplier.Id && p.IsActive);

        if (activeProducts)
        {
            MessageBox.Show("لا يمكن تعطيل هذا المورد لأنه يحتوي على منتجات نشطة.", "تحذير",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var confirm = MessageBox.Show($"هل تريد تعطيل المورد '{SelectedSupplier.Name}'؟", "تأكيد",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;

        var supplier = await context.Suppliers.FirstOrDefaultAsync(s => s.Id == SelectedSupplier.Id);
        if (supplier is null) return;

        supplier.IsActive = false;
        supplier.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        ClearForm();
        await LoadAsync();
    }
}