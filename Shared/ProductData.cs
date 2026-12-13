namespace Shop.Shared;

public record ProductDto(int Id, string Name, string Description, double Price, int Stock);

public static class ProductData
{
    public static List<ProductDto> Generate(int count) =>
        Enumerable.Range(1, count).Select(i => new ProductDto(
            i,
            $"Product {i}",
            $"Description of product number {i} from the online shop",
            10 + i % 90 + 0.99,
            i % 500)).ToList();
}