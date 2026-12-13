using System.Diagnostics;
using System.Text.Json;
using Grpc.Core;
using Grpc.Net.Client;
using Shop.Grpc;
using Shop.Shared;

const int Repeats = 20;
int[] sizes = { 10, 100, 1000, 10000 };
var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

using var http = new HttpClient { BaseAddress = new Uri("http://localhost:5001") };
using var channel = GrpcChannel.ForAddress("http://localhost:5002");
var grpc = new Catalog.CatalogClient(channel);

Console.WriteLine("Count;REST_bytes;gRPC_bytes;REST_ms;gRPC_ms;gRPC_stream_total_ms;gRPC_stream_first_ms");

foreach (var n in sizes)
{
    // загряване (JIT, отваряне на връзки) - не се брои
    await http.GetByteArrayAsync($"/api/products?count={n}");
    await grpc.GetProductsAsync(new ProductsRequest { Count = n });

    long restBytes = 0, grpcBytes = 0;
    double restMs = 0, grpcMs = 0, streamMs = 0, firstMs = 0;

    for (int i = 0; i < Repeats; i++)
    {
        // REST: заявка + десериализация на JSON
        var sw = Stopwatch.StartNew();
        var bytes = await http.GetByteArrayAsync($"/api/products?count={n}");
        var list = JsonSerializer.Deserialize<List<ProductDto>>(bytes, jsonOptions);
        sw.Stop();
        restMs += sw.Elapsed.TotalMilliseconds;
        restBytes = bytes.Length;

        // gRPC unary: заявка + десериализация на Protobuf (автоматично)
        sw.Restart();
        var reply = await grpc.GetProductsAsync(new ProductsRequest { Count = n });
        sw.Stop();
        grpcMs += sw.Elapsed.TotalMilliseconds;
        grpcBytes = reply.CalculateSize();

        // gRPC server streaming
        sw.Restart();
        using var call = grpc.StreamProducts(new ProductsRequest { Count = n });
        int received = 0;
        double first = 0;
        await foreach (var _ in call.ResponseStream.ReadAllAsync())
        {
            if (received == 0) first = sw.Elapsed.TotalMilliseconds;
            received++;
        }
        sw.Stop();
        streamMs += sw.Elapsed.TotalMilliseconds;
        firstMs += first;
    }

    Console.WriteLine(string.Join(';', n, restBytes, grpcBytes,
        (restMs / Repeats).ToString("F2"), (grpcMs / Repeats).ToString("F2"),
        (streamMs / Repeats).ToString("F2"), (firstMs / Repeats).ToString("F2")));
}