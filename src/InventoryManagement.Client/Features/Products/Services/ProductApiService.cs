using System.Net.Http.Json;
using InventoryManagement.Client.Features.Products.Models;

namespace InventoryManagement.Client.Features.Products.Services;

public class ProductApiService(IHttpClientFactory factory)
{
    private HttpClient Client => factory.CreateClient("AuthApiClient");

    public Task<List<ProductDto>?> GetAllAsync(string? category = null, int? threshold = null)
    {
        var url = "/api/products?";
        if (!string.IsNullOrWhiteSpace(category))
            url += $"category={Uri.EscapeDataString(category)}&";
        if (threshold.HasValue)
            url += $"lowStockThreshold={threshold.Value}";

        return Client.GetFromJsonAsync<List<ProductDto>>(url.TrimEnd('?', '&'));
    }

    public Task<ProductDto?> GetByIdAsync(Guid id) =>
        Client.GetFromJsonAsync<ProductDto>($"/api/products/{id}");

    public Task<HttpResponseMessage> CreateAsync(CreateProductRequest req) =>
        Client.PostAsJsonAsync("/api/products", req);

    public Task<HttpResponseMessage> UpdateAsync(Guid id, UpdateProductRequest req) =>
        Client.PutAsJsonAsync($"/api/products/{id}", req);

    public Task<HttpResponseMessage> DeleteAsync(Guid id) =>
        Client.DeleteAsync($"/api/products/{id}");

    public Task<List<StockMovementDto>?> GetMovementsAsync(Guid productId) =>
        Client.GetFromJsonAsync<List<StockMovementDto>>($"/api/products/{productId}/movements");

    public Task<HttpResponseMessage> RegisterMovementAsync(Guid productId, RegisterMovementRequest req) =>
        Client.PostAsJsonAsync($"/api/products/{productId}/movements", req);
}
