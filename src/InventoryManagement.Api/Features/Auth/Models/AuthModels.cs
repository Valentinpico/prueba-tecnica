namespace InventoryManagement.Api.Features.Auth.Models;

public record LoginRequest(string Email, string Password);

public record RegisterRequest(string Email, string Password);

public record ForgotPasswordRequest(string Email);

public record AuthResponse(string Token, string Email, DateTime ExpiresAt);
