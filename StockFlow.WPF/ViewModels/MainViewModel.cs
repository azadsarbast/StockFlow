using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using StockFlow.WPF.Services;

namespace StockFlow.WPF.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IServiceProvider _serviceProvider;
    private readonly LocalizationService _localizationService;

    [ObservableProperty] private string _currentPageTitle = string.Empty;
    [ObservableProperty] private string _currentPageDescription = string.Empty;
    [ObservableProperty] private object? _currentViewModel;

    public MainViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _localizationService = LocalizationService.Instance;
        _ = Navigate("Dashboard");
    }

    [RelayCommand]
    private void ToggleLanguage()
    {
        _localizationService.ToggleLanguage();
        RefreshPageInfo();
    }

    private void RefreshPageInfo()
    {
        var pageDestination = CurrentPageTitle.Replace(" ", string.Empty);
        if (pageDestination == "Dashboard" || CurrentPageTitle.Contains("Dashboard"))
        {
            CurrentPageTitle = GetResourceString("Page.Dashboard.Title");
            CurrentPageDescription = GetResourceString("Page.Dashboard.Description");
        }
        else if (pageDestination.Contains("Product") || CurrentPageTitle.Contains("Products"))
        {
            CurrentPageTitle = GetResourceString("Page.Products.Title");
            CurrentPageDescription = GetResourceString("Page.Products.Description");
        }
        else if (pageDestination.Contains("Categor") || CurrentPageTitle.Contains("Categories"))
        {
            CurrentPageTitle = GetResourceString("Page.Categories.Title");
            CurrentPageDescription = GetResourceString("Page.Categories.Description");
        }
        else if (pageDestination.Contains("Supplier") || CurrentPageTitle.Contains("Suppliers"))
        {
            CurrentPageTitle = GetResourceString("Page.Suppliers.Title");
            CurrentPageDescription = GetResourceString("Page.Suppliers.Description");
        }
        else if (pageDestination.Contains("Stock") || CurrentPageTitle.Contains("Stock"))
        {
            CurrentPageTitle = GetResourceString("Page.StockMovements.Title");
            CurrentPageDescription = GetResourceString("Page.StockMovements.Description");
        }
        else if (pageDestination.Contains("Report") || CurrentPageTitle.Contains("Reports"))
        {
            CurrentPageTitle = GetResourceString("Page.Reports.Title");
            CurrentPageDescription = GetResourceString("Page.Reports.Description");
        }
    }

    private string GetResourceString(string key)
    {
        var app = System.Windows.Application.Current;
        var resource = app?.Resources[key];
        return resource?.ToString() ?? key;
    }

    [RelayCommand]
    private async Task Navigate(string destination)
    {
        CurrentPageTitle = destination switch
        {
            "Dashboard" => GetResourceString("Page.Dashboard.Title"),
            "Products" => GetResourceString("Page.Products.Title"),
            "Categories" => GetResourceString("Page.Categories.Title"),
            "Suppliers" => GetResourceString("Page.Suppliers.Title"),
            "Stock Movements" => GetResourceString("Page.StockMovements.Title"),
            "Reports" => GetResourceString("Page.Reports.Title"),
            _ => string.Empty
        };

        CurrentPageDescription = destination switch
        {
            "Dashboard" => GetResourceString("Page.Dashboard.Description"),
            "Products" => GetResourceString("Page.Products.Description"),
            "Categories" => GetResourceString("Page.Categories.Description"),
            "Suppliers" => GetResourceString("Page.Suppliers.Description"),
            "Stock Movements" => GetResourceString("Page.StockMovements.Description"),
            "Reports" => GetResourceString("Page.Reports.Description"),
            _ => string.Empty
        };

        if (destination == "Dashboard")
        {
            var vm = _serviceProvider.GetRequiredService<DashboardViewModel>();
            CurrentViewModel = vm;
            await vm.LoadAsync();
        }
        else if (destination == "Products")
        {
            var vm = _serviceProvider.GetRequiredService<ProductsViewModel>();
            CurrentViewModel = vm;
            await vm.LoadAsync();
        }
        else if (destination == "Stock Movements")
        {
            var vm = _serviceProvider.GetRequiredService<StockMovementsViewModel>();
            CurrentViewModel = vm;
            await vm.LoadAsync();
        }
        else if (destination == "Categories")
        {
            var vm = _serviceProvider.GetRequiredService<CategoriesViewModel>();
            CurrentViewModel = vm;
            await vm.LoadAsync();
        }
        else if (destination == "Suppliers")
        {
            var vm = _serviceProvider.GetRequiredService<SuppliersViewModel>();
            CurrentViewModel = vm;
            await vm.LoadAsync();
        }
        else if (destination == "Reports")
        {
            var vm = _serviceProvider.GetRequiredService<ReportsViewModel>();
            CurrentViewModel = vm;
            await vm.LoadAsync();
        }
    }
}
