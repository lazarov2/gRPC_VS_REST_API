using Grpc.Core;
using Shop.Grpc;
using Shop.Shared;

public class CatalogService : Catalog.CatalogBase
{
    private static Product Map(ProductDto p) => new()
    {
        Id = p.Id, Name = p.Name, Description = p.Description,
        Price = p.Price, Stock = p.Stock
    };

    public override Task<ProductsReply> GetProducts(ProductsRequest req, ServerCallContext ctx)
    {
        var reply = new ProductsReply();
        reply.Products.AddRange(ProductData.Generate(req.Count).Select(Map));
        return Task.FromResult(reply);
    }

    public override async Task StreamProducts(ProductsRequest req,
        IServerStreamWriter<Product> stream, ServerCallContext ctx)
    {
        foreach (var p in ProductData.Generate(req.Count))
            await stream.WriteAsync(Map(p));
    }
}