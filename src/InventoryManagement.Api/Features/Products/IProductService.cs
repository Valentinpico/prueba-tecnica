using InventoryManagement.Api.Features.Products.Models;

namespace InventoryManagement.Api.Features.Products;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync(string? category, int? lowStockThreshold);
    Task<ProductDto?> GetByIdAsync(Guid id);
    Task<ProductDto> CreateAsync(CreateProductRequest request);
    Task<ProductDto> UpdateAsync(Guid id, UpdateProductRequest request);
    Task DeleteAsync(Guid id);
}
