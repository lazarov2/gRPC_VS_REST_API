using Shop.Shared;

var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/api/products", (int count) => ProductData.Generate(count));
app.Run();