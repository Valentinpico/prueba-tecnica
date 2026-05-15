namespace InventoryManagement.Client.Features.Auth.Services;

public class AuthTokenHandler(AuthService authService) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(authService.Token))
            request.Headers.Authorization = new("Bearer", authService.Token);

        return base.SendAsync(request, ct);
    }
}
