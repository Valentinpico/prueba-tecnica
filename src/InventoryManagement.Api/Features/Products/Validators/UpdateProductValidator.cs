using FluentValidation;
using InventoryManagement.Api.Features.Products.Models;

namespace InventoryManagement.Api.Features.Products.Validators;

public class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre es obligatorio.").MaximumLength(200);
        RuleFor(x => x.Category).NotEmpty().WithMessage("La categoría es obligatoria.").MaximumLength(100);
        RuleFor(x => x.QuantityInStock).GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo.");
        RuleFor(x => x.UnitPrice).GreaterThan(0).WithMessage("El precio debe ser mayor a cero.");
    }
}
