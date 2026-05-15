using InventoryManagement.Api.Common.Exceptions;

namespace InventoryManagement.Api.Common.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = ex switch
            {
                NotFoundException          => StatusCodes.Status404NotFound,
                ConflictException          => StatusCodes.Status409Conflict,
                UnprocessableException     => StatusCodes.Status422UnprocessableEntity,
                ArgumentException          => StatusCodes.Status400BadRequest,
                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                _                          => StatusCodes.Status500InternalServerError,
            };

            await context.Response.WriteAsJsonAsync(new
            {
                status = context.Response.StatusCode,
                error  = ex.Message,
            });
        }
    }
}
