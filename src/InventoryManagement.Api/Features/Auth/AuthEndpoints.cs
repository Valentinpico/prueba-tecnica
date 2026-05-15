using InventoryManagement.Api.Features.Auth.Models;

namespace InventoryManagement.Api.Features.Auth;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", Register).AllowAnonymous();
        group.MapPost("/login", Login).AllowAnonymous();

        return app;
    }

    private static async Task<IResult> Register(RegisterRequest request, IAuthService svc)
    {
        var (success, errors) = await svc.RegisterAsync(request);
        if (!success)
            return Results.BadRequest(new { errors });

        return Results.Created("/api/auth/users", null);
    }

    private static async Task<IResult> Login(LoginRequest request, IAuthService svc)
    {
        var result = await svc.LoginAsync(request);
        return result is null ? Results.Unauthorized() : Results.Ok(result);
    }
}
