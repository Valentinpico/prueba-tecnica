using FluentAssertions;
using InventoryManagement.Api.Common.Exceptions;
using InventoryManagement.Api.Features.Products;
using InventoryManagement.Api.Features.Products.Models;
using Moq;

namespace InventoryManagement.Tests.Features.Products;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repo = new();
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _sut = new ProductService(_repo.Object);
    }

    [Fact]
    public async Task CreateAsync_valid_product_returns_dto()
    {
        var request = new CreateProductRequest("Widget", "W-001", "Parts", 10, 9.99m);
        _repo.Setup(r => r.ExistsBySKUAsync("W-001", null)).ReturnsAsync(false);
        _repo.Setup(r => r.AddAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);
        _repo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await _sut.CreateAsync(request);

        result.Name.Should().Be("Widget");
        result.SKU.Should().Be("W-001");
        result.Category.Should().Be("Parts");
        result.QuantityInStock.Should().Be(10);
        result.UnitPrice.Should().Be(9.99m);
    }

    [Fact]
    public async Task CreateAsync_duplicate_sku_throws_ConflictException()
    {
        var request = new CreateProductRequest("Widget", "W-001", "Parts", 10, 9.99m);
        _repo.Setup(r => r.ExistsBySKUAsync("W-001", null)).ReturnsAsync(true);

        var act = async () => await _sut.CreateAsync(request);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task UpdateAsync_product_not_found_throws_NotFoundException()
    {
        var id = Guid.NewGuid();
        var request = new UpdateProductRequest("Widget", "Parts", 10, 9.99m);
        _repo.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Product?)null);

        var act = async () => await _sut.UpdateAsync(id, request);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_product_not_found_throws_NotFoundException()
    {
        var id = Guid.NewGuid();
        _repo.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Product?)null);

        var act = async () => await _sut.DeleteAsync(id);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetAllAsync_filters_by_category_when_provided()
    {
        var products = new List<Product>
        {
            new() { Id = Guid.NewGuid(), Name = "A", SKU = "A-1", Category = "Parts", QuantityInStock = 5, UnitPrice = 1m },
        };
        _repo.Setup(r => r.GetAllAsync("Parts", null)).ReturnsAsync(products);

        var result = await _sut.GetAllAsync("Parts", null);

        result.Should().HaveCount(1);
        result[0].Category.Should().Be("Parts");
    }

    [Fact]
    public async Task GetAllAsync_filters_by_low_stock_threshold_when_provided()
    {
        var products = new List<Product>
        {
            new() { Id = Guid.NewGuid(), Name = "B", SKU = "B-1", Category = "Tools", QuantityInStock = 3, UnitPrice = 2m },
        };
        _repo.Setup(r => r.GetAllAsync(null, 5)).ReturnsAsync(products);

        var result = await _sut.GetAllAsync(null, 5);

        result.Should().HaveCount(1);
        result[0].QuantityInStock.Should().Be(3);
    }
}
