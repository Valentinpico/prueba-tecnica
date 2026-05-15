using FluentValidation;
using InventoryManagement.Api.Features.StockMovements.Models;
using InventoryManagement.Api.Features.StockMovements.Validators;
using InventoryManagement.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Features.StockMovements;

public static class StockMovementEndpoints
{
    public static IEndpointRouteBuilder MapStockMovementEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products/{productId:guid}/movements")
            .WithTags("StockMovements")
            .RequireAuthorization();

        group.MapPost("/", Register);
        group.MapGet("/", GetAll);

        return app;
    }

    private static async Task<IResult> Register(
        Guid productId,
        RegisterMovementRequest request,
        IValidator<RegisterMovementRequest> validator,
        OutboundStockValidator stockValidator,
        AppDbContext db)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var stockError = await stockValidator.ValidateAsync(productId, request);
        if (stockError is not null)
            return Results.UnprocessableEntity(new { error = stockError });

        var product = await db.Products.FindAsync(productId);
        if (product is null)
            return Results.NotFound();

        var movement = new StockMovement
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Type = request.Type,
            Quantity = request.Quantity,
            Reason = request.Reason,
            Timestamp = DateTime.UtcNow,
        };

        product.QuantityInStock += request.Type == MovementType.Inbound
            ? request.Quantity
            : -request.Quantity;

        db.StockMovements.Add(movement);
        await db.SaveChangesAsync();

        return Results.Created(
            $"/api/products/{productId}/movements/{movement.Id}",
            ToDto(movement));
    }

    private static async Task<IResult> GetAll(Guid productId, AppDbContext db)
    {
        var exists = await db.Products.AnyAsync(p => p.Id == productId);
        if (!exists)
            return Results.NotFound();

        var movements = await db.StockMovements
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.Timestamp)
            .Select(m => ToDto(m))
            .ToListAsync();

        return Results.Ok(movements);
    }

    private static StockMovementDto ToDto(StockMovement m) => new(
        m.Id, m.ProductId, m.Type.ToString(), m.Quantity, m.Reason, m.Timestamp);
}
