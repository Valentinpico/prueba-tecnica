namespace InventoryManagement.Client.Features.Products.Models;

public record ProductDto(
    Guid Id,
    string Name,
    string SKU,
    string Category,
    int QuantityInStock,
    decimal UnitPrice,
    DateTime CreatedAt,
    string? CreatedBy,
    string? UpdatedBy,
    DateTime? UpdatedAt
);

public record StockMovementDto(
    Guid Id,
    Guid ProductId,
    string Type,
    int Quantity,
    string Reason,
    DateTime Timestamp
);

public record CreateProductRequest(
    string Name,
    string SKU,
    string Category,
    int QuantityInStock,
    decimal UnitPrice
);

public record UpdateProductRequest(
    string Name,
    string Category,
    int QuantityInStock,
    decimal UnitPrice
);

public record RegisterMovementRequest(
    string Type,
    int Quantity,
    string Reason
);
