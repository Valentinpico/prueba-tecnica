using InventoryManagement.Api.Common.Exceptions;
using InventoryManagement.Api.Features.Products.Models;

namespace InventoryManagement.Api.Features.Products;

public class ProductService(IProductRepository repository) : IProductService
{
    public async Task<List<ProductDto>> GetAllAsync(string? category, int? lowStockThreshold)
    {
        var products = await repository.GetAllAsync(category, lowStockThreshold);
        return products.Select(ToDto).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        var product = await repository.GetByIdAsync(id);
        return product is null ? null : ToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        if (await repository.ExistsBySKUAsync(request.SKU))
            throw new ConflictException($"SKU '{request.SKU}' already exists.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            SKU = request.SKU,
            Category = request.Category,
            QuantityInStock = request.QuantityInStock,
            UnitPrice = request.UnitPrice,
        };

        await repository.AddAsync(product);
        await repository.SaveChangesAsync();

        return ToDto(product);
    }

    public async Task<ProductDto> UpdateAsync(Guid id, UpdateProductRequest request)
    {
        var product = await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Product {id} not found.");

        product.Name = request.Name;
        product.Category = request.Category;
        product.QuantityInStock = request.QuantityInStock;
        product.UnitPrice = request.UnitPrice;

        await repository.UpdateAsync(product);
        await repository.SaveChangesAsync();

        return ToDto(product);
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Product {id} not found.");

        await repository.DeleteAsync(product);
        await repository.SaveChangesAsync();
    }

    private static ProductDto ToDto(Product p) => new(
        p.Id, p.Name, p.SKU, p.Category,
        p.QuantityInStock, p.UnitPrice, p.CreatedAt,
        p.CreatedBy, p.UpdatedBy, p.UpdatedAt);
}
