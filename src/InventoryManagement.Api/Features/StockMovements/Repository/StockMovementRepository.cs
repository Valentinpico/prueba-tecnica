using InventoryManagement.Api.Common.Persistence;
using InventoryManagement.Api.Features.StockMovements.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Features.StockMovements;

public class StockMovementRepository(AppDbContext db) : IStockMovementRepository
{
    public async Task AddAsync(StockMovement movement) =>
        await db.StockMovements.AddAsync(movement);

    public Task<List<StockMovement>> GetByProductIdAsync(Guid productId) =>
        db.StockMovements
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
