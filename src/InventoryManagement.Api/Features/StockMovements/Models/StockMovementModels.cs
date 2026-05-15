namespace InventoryManagement.Api.Features.StockMovements.Models;

public record StockMovementDto(
    Guid Id,
    Guid ProductId,
    string Type,
    int Quantity,
    string Reason,
    DateTime Timestamp
);

public record RegisterMovementRequest(
    MovementType Type,
    int Quantity,
    string Reason
);
