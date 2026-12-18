using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StockFlow.Core.Interfaces;
using StockFlow.Infrastructure.Persistence;
using StockFlow.Infrastructure.Services;

namespace StockFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContextFactory<StockFlowDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IInventoryService, InventoryService>();

        return services;
    }
}