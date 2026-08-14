using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
var app = builder.Build();



app.MapOpenApi();              // Generates the openapi/v1.json endpoint
app.MapScalarApiReference(options =>
{
    options.WithTitle("My .NET 10 API")
           .WithTheme(ScalarTheme.DeepSpace);
});
//app.MapGet("/", () =>
//{
//    return Results.Ok(new
//    {
//        message = "Hello from .NET 10!",
//        environment = app.Environment.EnvironmentName,
//        time = DateTime.UtcNow
//    });
//});

app.MapGet("/api/products", () =>
{
    var products = new[]
    {
        new { Id = 1, Name = "Laptop", Price = 1500 },
        new { Id = 2, Name = "Mouse", Price = 50 },
        new { Id = 3, Name = "Keyboard", Price = 100 }
    };

    return Results.Ok(products);
});
app.UseHttpsRedirection();

app.Run();