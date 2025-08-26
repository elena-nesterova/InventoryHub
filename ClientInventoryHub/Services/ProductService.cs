using Shared;
using Shared.Model;
using System.Net.Http.Json;

public class ProductService
{
    private Product[]? _products;
    private readonly HttpClient _http;

    public ProductService(HttpClient http)
    {
        _http = http;
    }

    public async Task<Product[]> GetProductsAsync()
    {
        if (_products == null)
        {
            _products = await _http.GetFromJsonAsync<Product[]>($"http://localhost:5171{ApiRoutes.ProductList}");
        }
        return _products!;
    }
}
