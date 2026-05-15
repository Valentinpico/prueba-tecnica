using InventoryManagement.Api.Common.Persistence;
using InventoryManagement.Api.Features.Products.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Features.Products;

public class ProductRepository(AppDbContext db) : IProductRepository
{
    public Task<List<Product>> GetAllAsync(string? category, int? lowStockThreshold)
    {
        var query = db.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category);

        if (lowStockThreshold.HasValue)
            query = query.Where(p => p.QuantityInStock <= lowStockThreshold.Value);

        return query.OrderBy(p => p.Name).ToListAsync();
    }

    public Task<Product?> GetByIdAsync(Guid id) =>
        db.Products.FindAsync(id).AsTask();

    public Task<bool> ExistsBySKUAsync(string sku, Guid? excludeId = null)
    {
        var query = db.Products.Where(p => p.SKU == sku);
        if (excludeId.HasValue)
            query = query.Where(p => p.Id != excludeId.Value);
        return query.AnyAsync();
    }

    public async Task AddAsync(Product product) =>
        await db.Products.AddAsync(product);

    public Task UpdateAsync(Product product)
    {
        db.Products.Update(product);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Product product)
    {
        db.Products.Remove(product);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
