using FluentValidation;
using InventoryManagement.Api.Features.Products.Models;
using InventoryManagement.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Features.Products;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products").RequireAuthorization();

        group.MapGet("/", GetAll);
        group.MapGet("/{id:guid}", GetById);
        group.MapPost("/", Create);
        group.MapPut("/{id:guid}", Update);
        group.MapDelete("/{id:guid}", Delete);

        return app;
    }

    private static async Task<IResult> GetAll(
        AppDbContext db,
        string? category = null,
        int? lowStockThreshold = null)
    {
        var query = db.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category == category);

        if (lowStockThreshold.HasValue)
            query = query.Where(p => p.QuantityInStock <= lowStockThreshold.Value);

        var products = await query
            .OrderBy(p => p.Name)
            .Select(p => ToDto(p))
            .ToListAsync();

        return Results.Ok(products);
    }

    private static async Task<IResult> GetById(Guid id, AppDbContext db)
    {
        var product = await db.Products.FindAsync(id);
        return product is null ? Results.NotFound() : Results.Ok(ToDto(product));
    }

    private static async Task<IResult> Create(
        CreateProductRequest request,
        IValidator<CreateProductRequest> validator,
        AppDbContext db)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        if (await db.Products.AnyAsync(p => p.SKU == request.SKU))
            return Results.Conflict(new { error = $"SKU '{request.SKU}' already exists." });

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            SKU = request.SKU,
            Category = request.Category,
            QuantityInStock = request.QuantityInStock,
            UnitPrice = request.UnitPrice,
        };

        db.Products.Add(product);
        await db.SaveChangesAsync();

        return Results.Created($"/api/products/{product.Id}", ToDto(product));
    }

    private static async Task<IResult> Update(
        Guid id,
        UpdateProductRequest request,
        IValidator<UpdateProductRequest> validator,
        AppDbContext db)
    {
        var validation = await validator.ValidateAsync(request);
        if (!validation.IsValid)
            return Results.ValidationProblem(validation.ToDictionary());

        var product = await db.Products.FindAsync(id);
        if (product is null)
            return Results.NotFound();

        product.Name = request.Name;
        product.Category = request.Category;
        product.QuantityInStock = request.QuantityInStock;
        product.UnitPrice = request.UnitPrice;

        await db.SaveChangesAsync();
        return Results.Ok(ToDto(product));
    }

    private static async Task<IResult> Delete(Guid id, AppDbContext db)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null)
            return Results.NotFound();

        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    private static ProductDto ToDto(Product p) => new(
        p.Id, p.Name, p.SKU, p.Category,
        p.QuantityInStock, p.UnitPrice, p.CreatedAt,
        p.CreatedBy, p.UpdatedBy);
}
