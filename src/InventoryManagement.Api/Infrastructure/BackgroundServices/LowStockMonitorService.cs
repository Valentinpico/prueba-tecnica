using InventoryManagement.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Infrastructure.BackgroundServices;

public class LowStockMonitorService(IServiceScopeFactory scopeFactory, IConfiguration config, ILogger<LowStockMonitorService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalMinutes = config.GetValue("LowStock:CheckIntervalMinutes", 5);
        var interval = TimeSpan.FromMinutes(intervalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            await CheckLowStockAsync(stoppingToken);
            await Task.Delay(interval, stoppingToken);
        }
    }

    private async Task CheckLowStockAsync(CancellationToken ct)
    {
        var threshold = config.GetValue("LowStock:Threshold", 10);

        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var lowStockProducts = await db.Products
            .Where(p => p.QuantityInStock <= threshold)
            .Select(p => new { p.Name, p.SKU, p.QuantityInStock })
            .ToListAsync(ct);

        foreach (var product in lowStockProducts)
        {
            logger.LogWarning(
                "Low stock alert: {ProductName} (SKU: {SKU}) has {Quantity} units remaining (threshold: {Threshold})",
                product.Name, product.SKU, product.QuantityInStock, threshold);
        }
    }
}
