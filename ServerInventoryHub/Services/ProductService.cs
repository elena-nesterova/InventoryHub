using Microsoft.Extensions.Caching.Memory;
using Shared.Model;

public class ProductService
{
    private readonly IMemoryCache _cache;
    private const string CacheKey = "products";

    public ProductService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Product[] GetProducts()
    {
        if (!_cache.TryGetValue(CacheKey, out Product[]? products))
        {
            products = new[]
            {
                new Product { Id = 1, Name = "Laptop", Price = 1200.50, Stock = 25, Category = new Category { Id = 101, Name = "Electronics" }},
                new Product { Id = 2, Name = "Headphones", Price = 50.00, Stock = 100, Category = new Category { Id = 102, Name = "Accessories" }},
                new Product { Id = 3, Name = "Keyboard", Price = 80.75, Stock = 50, Category = new Category { Id = 101, Name = "Electronics" }},
                new Product { Id = 4, Name = "Mouse", Price = 40.25, Stock = 75, Category = new Category { Id = 101, Name = "Electronics" }},
                new Product { Id = 5, Name = "Monitor", Price = 300.00, Stock = 30, Category = new Category { Id = 101, Name = "Electronics" }},
                new Product { Id = 6, Name = "USB Cable", Price = 10.00, Stock = 200, Category = new Category { Id = 102, Name = "Accessories" }},
                new Product { Id = 7, Name = "Webcam", Price = 150.00, Stock = 40, Category = new Category { Id = 101, Name = "Electronics" }},
                new Product { Id = 8, Name = "External Hard Drive", Price = 100.00, Stock = 60, Category = new Category { Id = 101, Name = "Electronics" }}
            
            };
            _cache.Set(CacheKey, products, TimeSpan.FromMinutes(30));
        }
        return products ?? Array.Empty<Product>();
    }
}