using InventoryManagement.Api.Features.StockMovements.Models;

namespace InventoryManagement.Api.Features.StockMovements;

public interface IStockMovementService
{
    Task<StockMovementDto> RegisterAsync(Guid productId, RegisterMovementRequest request);
    Task<List<StockMovementDto>> GetByProductIdAsync(Guid productId);
}
