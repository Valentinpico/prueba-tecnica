using System.Net.Http.Json;
using System.Text.Json;
using InventoryManagement.Client.Models;
using Microsoft.JSInterop;

namespace InventoryManagement.Client.Features.Auth;

public class AuthService(IJSRuntime js, IHttpClientFactory clientFactory)
{
    private const string TokenKey = "auth_token";

    public string? Token { get; private set; }

    public async Task InitializeAsync()
    {
        Token = await js.InvokeAsync<string?>("localStorage.getItem", TokenKey);
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(Token);

    public async Task<bool> LoginAsync(string email, string password)
    {
        var client = clientFactory.CreateClient("ApiClient");
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));

        if (!response.IsSuccessStatusCode)
            return false;

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        if (auth is null)
            return false;

        Token = auth.Token;
        await js.InvokeVoidAsync("localStorage.setItem", TokenKey, Token);
        return true;
    }

    public async Task LogoutAsync()
    {
        Token = null;
        await js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
    }
}
