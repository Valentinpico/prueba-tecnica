using InventoryManagement.Api.Common.Middleware;
using InventoryManagement.Api.Features.Auth;
using InventoryManagement.Api.Features.Products;
using InventoryManagement.Api.Features.StockMovements;

namespace InventoryManagement.Api.Common.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseMiddleware<ExceptionMiddleware>();
        app.UseCors("BlazorClient");
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapAuthEndpoints();
        app.MapProductEndpoints();
        app.MapStockMovementEndpoints();
        return app;
    }
}
