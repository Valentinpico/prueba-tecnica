using InventoryManagement.Api.Common.Exceptions;
using InventoryManagement.Api.Features.Products;
using InventoryManagement.Api.Features.StockMovements.Models;

namespace InventoryManagement.Api.Features.StockMovements;

public class StockMovementService(IStockMovementRepository movementRepository, IProductRepository productRepository) : IStockMovementService
{
    public async Task<StockMovementDto> RegisterAsync(Guid productId, RegisterMovementRequest request)
    {
        var product = await productRepository.GetByIdAsync(productId)
            ?? throw new NotFoundException($"Product {productId} not found.");

        if (request.Type == MovementType.Outbound && request.Quantity > product.QuantityInStock)
            throw new UnprocessableException(
                $"Insufficient stock. Available: {product.QuantityInStock}, requested: {request.Quantity}.");

        product.QuantityInStock += request.Type == MovementType.Inbound
            ? request.Quantity
            : -request.Quantity;

        var movement = new StockMovement
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Type = request.Type,
            Quantity = request.Quantity,
            Reason = request.Reason,
            Timestamp = DateTime.UtcNow,
        };

        await movementRepository.AddAsync(movement);
        await productRepository.UpdateAsync(product);
        await movementRepository.SaveChangesAsync();

        return ToDto(movement);
    }

    public async Task<List<StockMovementDto>> GetByProductIdAsync(Guid productId)
    {
        var movements = await movementRepository.GetByProductIdAsync(productId);
        return movements.Select(ToDto).ToList();
    }

    private static StockMovementDto ToDto(StockMovement m) =>
        new(m.Id, m.ProductId, m.Type.ToString(), m.Quantity, m.Reason, m.Timestamp);
}
