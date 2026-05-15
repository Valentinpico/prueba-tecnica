namespace InventoryManagement.Client.Features.Auth.Services;

public class AuthTokenHandler(AuthService authService) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        await authService.InitializeAsync();
        if (!string.IsNullOrEmpty(authService.Token))
            request.Headers.Authorization = new("Bearer", authService.Token);

        return await base.SendAsync(request, ct);
    }
}
