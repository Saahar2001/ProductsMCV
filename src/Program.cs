using ProductApplication.src.models;
using ProductApplication.src.services;
using Microsoft.AspNetCore.Builder;

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddScoped<ProductService>();
//builder.Services.AddSingleton<ProductService>(); run all code once 

var app = builder.Build();

app.UseHttpsRedirection();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => "Welcome to the Product API");

//1-	Get all the products in the object
app.MapGet("/products", (ProductService productService) => productService.GetProducts());

//2-	Get one product based on the ID
app.MapGet("/products/{id}", (int id, ProductService productService) =>
{
    var product = productService.GetProductById(id);
    return product is not null ? Results.Ok(product) : Results.NotFound();
});

//3-	Get the products ordered by price
app.MapGet("/products/order/price", (ProductService productService) =>
{
    var products = productService.GetProductsOrderedByPrice();
    return Results.Ok(products);
});

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
