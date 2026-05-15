using FluentValidation;
using InventoryManagement.Api.Features.StockMovements.Models;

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
        IStockMovementService svc)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        try
        {
            var result = await svc.RegisterAsync(productId, request);
            return Results.Created($"/api/products/{productId}/movements/{result.Id}", result);
        }
        catch (KeyNotFoundException)
        {
            return Results.NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Results.UnprocessableEntity(new { error = ex.Message });
        }
    }

    private static async Task<IResult> GetAll(Guid productId, IStockMovementService svc)
    {
        var result = await svc.GetByProductIdAsync(productId);
        return Results.Ok(result);
    }
}
