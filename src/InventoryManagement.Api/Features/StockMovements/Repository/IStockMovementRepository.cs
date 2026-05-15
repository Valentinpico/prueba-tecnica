using InventoryManagement.Api.Features.StockMovements.Models;

namespace InventoryManagement.Api.Features.StockMovements;

public interface IStockMovementRepository
{
    Task AddAsync(StockMovement movement);
    Task<List<StockMovement>> GetByProductIdAsync(Guid productId);
    Task SaveChangesAsync();
}
