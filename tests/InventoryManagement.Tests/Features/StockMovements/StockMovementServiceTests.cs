using FluentAssertions;
using InventoryManagement.Api.Common.Exceptions;
using InventoryManagement.Api.Features.Products;
using InventoryManagement.Api.Features.Products.Models;
using InventoryManagement.Api.Features.StockMovements;
using InventoryManagement.Api.Features.StockMovements.Models;
using Moq;

namespace InventoryManagement.Tests.Features.StockMovements;

public class StockMovementServiceTests
{
    private readonly Mock<IStockMovementRepository> _movRepo = new();
    private readonly Mock<IProductRepository> _prodRepo = new();
    private readonly StockMovementService _sut;

    public StockMovementServiceTests()
    {
        _sut = new StockMovementService(_movRepo.Object, _prodRepo.Object);
    }

    [Fact]
    public async Task RegisterAsync_outbound_exceeds_stock_throws_UnprocessableException_with_message()
    {
        var productId = Guid.NewGuid();
        var product = new Product { Id = productId, Name = "Widget", SKU = "W-1", Category = "Parts", QuantityInStock = 5, UnitPrice = 1m };
        _prodRepo.Setup(r => r.GetByIdAsync(productId)).ReturnsAsync(product);

        var request = new RegisterMovementRequest(MovementType.Outbound, 10, "Sale");
        var act = async () => await _sut.RegisterAsync(productId, request);

        var ex = await act.Should().ThrowAsync<UnprocessableException>();
        ex.Which.Message.Should().Contain("Insufficient stock");
    }

    [Fact]
    public async Task RegisterAsync_outbound_equals_stock_succeeds_and_stock_becomes_zero()
    {
        var productId = Guid.NewGuid();
        var product = new Product { Id = productId, Name = "Widget", SKU = "W-1", Category = "Parts", QuantityInStock = 5, UnitPrice = 1m };
        _prodRepo.Setup(r => r.GetByIdAsync(productId)).ReturnsAsync(product);
        _movRepo.Setup(r => r.AddAsync(It.IsAny<StockMovement>())).Returns(Task.CompletedTask);
        _movRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
        _prodRepo.Setup(r => r.UpdateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

        var request = new RegisterMovementRequest(MovementType.Outbound, 5, "Sale");
        await _sut.RegisterAsync(productId, request);

        product.QuantityInStock.Should().Be(0);
    }

    [Fact]
    public async Task RegisterAsync_inbound_increases_stock_by_quantity()
    {
        var productId = Guid.NewGuid();
        var product = new Product { Id = productId, Name = "Widget", SKU = "W-1", Category = "Parts", QuantityInStock = 5, UnitPrice = 1m };
        _prodRepo.Setup(r => r.GetByIdAsync(productId)).ReturnsAsync(product);
        _movRepo.Setup(r => r.AddAsync(It.IsAny<StockMovement>())).Returns(Task.CompletedTask);
        _movRepo.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);
        _prodRepo.Setup(r => r.UpdateAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

        var request = new RegisterMovementRequest(MovementType.Inbound, 10, "Restock");
        await _sut.RegisterAsync(productId, request);

        product.QuantityInStock.Should().Be(15);
    }

    [Fact]
    public async Task RegisterAsync_product_not_found_throws_NotFoundException()
    {
        var productId = Guid.NewGuid();
        _prodRepo.Setup(r => r.GetByIdAsync(productId)).ReturnsAsync((Product?)null);

        var request = new RegisterMovementRequest(MovementType.Inbound, 5, "Restock");
        var act = async () => await _sut.RegisterAsync(productId, request);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetByProductIdAsync_returns_movements_ordered_by_timestamp_descending()
    {
        var productId = Guid.NewGuid();
        var older = new StockMovement { Id = Guid.NewGuid(), ProductId = productId, Type = MovementType.Inbound, Quantity = 5, Reason = "A", Timestamp = DateTime.UtcNow.AddMinutes(-10) };
        var newer = new StockMovement { Id = Guid.NewGuid(), ProductId = productId, Type = MovementType.Outbound, Quantity = 2, Reason = "B", Timestamp = DateTime.UtcNow };

        _movRepo.Setup(r => r.GetByProductIdAsync(productId)).ReturnsAsync([newer, older]);

        var result = await _sut.GetByProductIdAsync(productId);

        result.Should().HaveCount(2);
        result[0].Timestamp.Should().BeAfter(result[1].Timestamp);
    }
}
