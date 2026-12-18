using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StockFlow.Infrastructure;
using StockFlow.Infrastructure.Persistence;
using System.Windows;

namespace StockFlow.WPF;

public partial class App : Application
{
    public static IHost AppHost { get; private set; } = null!;

    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                const string connectionString =
                    "Server=.\\SQLEXPRESS;Database=StockFlowDb;Trusted_Connection=True;TrustServerCertificate=True;";

                services.AddInfrastructure(connectionString);

                services.AddSingleton<StockFlow.WPF.ViewModels.MainViewModel>();

                services.AddTransient<StockFlow.WPF.ViewModels.DashboardViewModel>();

                services.AddTransient<StockFlow.WPF.ViewModels.ProductsViewModel>();

                services.AddTransient<StockFlow.WPF.ViewModels.StockMovementsViewModel>();

                services.AddTransient<StockFlow.WPF.ViewModels.CategoriesViewModel>();

                services.AddTransient<StockFlow.WPF.ViewModels.SuppliersViewModel>();

                services.AddTransient<StockFlow.WPF.ViewModels.ReportsViewModel>();
                // تسجيل النافذة الرئيسية
                services.AddSingleton<MainWindow>();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await AppHost.StartAsync();

        // تعبئة البيانات الأساسية تلقائياً إذا كانت الجداول فارغة
        var contextFactory = AppHost.Services.GetRequiredService<IDbContextFactory<StockFlowDbContext>>();
        await DatabaseSeeder.SeedAsync(contextFactory);

        var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await AppHost.StopAsync();
        AppHost.Dispose();

        base.OnExit(e);
    }
}