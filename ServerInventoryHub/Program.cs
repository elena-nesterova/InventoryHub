using Microsoft.Extensions.Caching.Memory;
using Shared.Model;
using Shared;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});
builder.Services.AddMemoryCache();

builder.Services.AddScoped<ProductService>();

var app = builder.Build();

app.UseCors();

app.MapGet(ApiRoutes.ProductList, (ProductService productService) =>
{
    return productService.GetProducts();
});

app.Run();