namespace InventoryManagement.Api.Features.Products.Models;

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
