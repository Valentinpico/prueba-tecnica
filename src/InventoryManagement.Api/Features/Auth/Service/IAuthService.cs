using InventoryManagement.Api.Features.Auth.Models;

namespace InventoryManagement.Api.Features.Auth;

public interface IAuthService
{
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task<(bool Success, IEnumerable<string> Errors)> RegisterAsync(RegisterRequest request);
    Task<(bool Success, IEnumerable<string> Errors)> ForgotPasswordAsync(ForgotPasswordRequest request);
}
