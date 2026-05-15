using FluentValidation;
using InventoryManagement.Api.Features.StockMovements.Models;
using InventoryManagement.Api.Common.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Features.StockMovements.Validators;

public class RegisterMovementValidator : AbstractValidator<RegisterMovementRequest>
{
    public RegisterMovementValidator()
    {
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");
        RuleFor(x => x.Reason).NotEmpty().WithMessage("El motivo es obligatorio.").MaximumLength(500).WithMessage("El motivo no puede exceder 500 caracteres.");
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
