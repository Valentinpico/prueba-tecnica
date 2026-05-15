using FluentValidation;
using InventoryManagement.Api.Features.StockMovements.Models;
using InventoryManagement.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Features.StockMovements.Validators;

public class RegisterMovementValidator : AbstractValidator<RegisterMovementRequest>
{
    public RegisterMovementValidator()
    {
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than zero.");
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}

public class OutboundStockValidator(AppDbContext db)
{
    public async Task<string?> ValidateAsync(Guid productId, RegisterMovementRequest request)
    {
        if (request.Type != MovementType.Outbound)
            return null;

        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (product is null)
            return "Product not found.";

        if (request.Quantity > product.QuantityInStock)
            return $"Insufficient stock. Available: {product.QuantityInStock}, requested: {request.Quantity}.";

        return null;
    }
}
