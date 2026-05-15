namespace InventoryManagement.Client.Features.Auth.Models;

public record LoginRequest(string Email, string Password);

public record AuthResponse(string Token, string Email, DateTime ExpiresAt);
