using InventoryManagement.Api.Features.Products.Models;

namespace InventoryManagement.Api.Features.Products;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(string? category, int? lowStockThreshold);
    Task<Product?> GetByIdAsync(Guid id);
    Task<bool> ExistsBySKUAsync(string sku, Guid? excludeId = null);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
    Task SaveChangesAsync();
}
