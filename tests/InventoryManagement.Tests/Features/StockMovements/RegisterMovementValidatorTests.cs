using FluentAssertions;
using InventoryManagement.Api.Features.Products.Models;
using InventoryManagement.Api.Features.StockMovements.Models;
using InventoryManagement.Api.Features.StockMovements.Validators;
using InventoryManagement.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace InventoryManagement.Tests.Features.StockMovements;

public class RegisterMovementValidatorTests
{
    private readonly RegisterMovementValidator _validator = new();

    [Fact]
    public async Task Valid_inbound_movement_passes()
    {
        var request = new RegisterMovementRequest(MovementType.Inbound, 5, "Restock");
        var result = await _validator.ValidateAsync(request);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Zero_quantity_fails()
    {
        var request = new RegisterMovementRequest(MovementType.Inbound, 0, "Restock");
        var result = await _validator.ValidateAsync(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Quantity");
    }

    [Fact]
    public async Task Negative_quantity_fails()
    {
        var request = new RegisterMovementRequest(MovementType.Outbound, -3, "Return");
        var result = await _validator.ValidateAsync(request);
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Empty_reason_fails()
    {
        var request = new RegisterMovementRequest(MovementType.Inbound, 5, "");
        var result = await _validator.ValidateAsync(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == "Reason");
    }
}

public class OutboundStockValidatorTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var httpContextAccessor = new Mock<IHttpContextAccessor>();
        httpContextAccessor.Setup(x => x.HttpContext).Returns((HttpContext?)null);

        return new AppDbContext(options, httpContextAccessor.Object);
    }

    [Fact]
    public async Task Outbound_exceeding_stock_returns_error()
    {
        var db = CreateDb();
        var product = new Product { Id = Guid.NewGuid(), Name = "Widget", SKU = "W-001", Category = "Parts", QuantityInStock = 5, UnitPrice = 9.99m, CreatedAt = DateTime.UtcNow };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var validator = new OutboundStockValidator(db);
        var request = new RegisterMovementRequest(MovementType.Outbound, 10, "Sale");

        var error = await validator.ValidateAsync(product.Id, request);

        error.Should().NotBeNull();
        error.Should().Contain("Insufficient stock");
    }

    [Fact]
    public async Task Outbound_equal_to_stock_is_valid()
    {
        var db = CreateDb();
        var product = new Product { Id = Guid.NewGuid(), Name = "Widget", SKU = "W-002", Category = "Parts", QuantityInStock = 5, UnitPrice = 9.99m, CreatedAt = DateTime.UtcNow };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var validator = new OutboundStockValidator(db);
        var request = new RegisterMovementRequest(MovementType.Outbound, 5, "Sale");

        var error = await validator.ValidateAsync(product.Id, request);

        error.Should().BeNull();
    }

    [Fact]
    public async Task Inbound_never_triggers_stock_validation()
    {
        var db = CreateDb();
        var product = new Product { Id = Guid.NewGuid(), Name = "Widget", SKU = "W-003", Category = "Parts", QuantityInStock = 0, UnitPrice = 9.99m, CreatedAt = DateTime.UtcNow };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var validator = new OutboundStockValidator(db);
        var request = new RegisterMovementRequest(MovementType.Inbound, 100, "Restock");

        var error = await validator.ValidateAsync(product.Id, request);

        error.Should().BeNull();
    }

    [Fact]
    public async Task Unknown_product_returns_error()
    {
        var db = CreateDb();
        var validator = new OutboundStockValidator(db);
        var request = new RegisterMovementRequest(MovementType.Outbound, 1, "Sale");

        var error = await validator.ValidateAsync(Guid.NewGuid(), request);

        error.Should().Be("Product not found.");
    }
}
