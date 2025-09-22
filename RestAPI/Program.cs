using Conteracts;
using Domain.Aggregates.Orders;
using Domain.Aggregates.Products;
using Domain.Exceptions;
using Infrastructure;
using Infrastructure.Services;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Scalar.AspNetCore;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Sqlite") ?? "Data Source=app.db";

builder.Services.AddInfrastractureServices(connectionString);

builder.Services.AddMemoryCache();

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("orders", opt =>
    {
        opt.PermitLimit = 20;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });
});

builder.Services.AddResponseCompression();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseRequestLocalization();
app.UseExceptionHandler();
app.UseResponseCompression();
app.UseExceptionHandler();

if (app.Environment.IsProduction() is false)
{
    // TODO: This line write log in output terminal
    // app.UseSerilogRequestLogging(options => { options.IncludeQueryInRequestPath = true; });
}

if (app.Environment.IsProduction())
    app.UseHsts();

app.UseRouting();

app.MapOpenApi();
app.MapScalarApiReference(option =>
{
    option.Title = "Test Code Scalar RestApi";
    option.Theme = ScalarTheme.BluePlanet;
    option.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
    option.ShowSidebar = true;
    option.AddDocuments
    (
        new ScalarDocument("v1", "Panel")
    );
});

app.UseRateLimiter();

app.MapGet("/api/products", async (IReadRepository<Product> repo, IMemoryCache cache, CancellationToken ct) =>
{
    const string cacheKey = "products_all";

    if (!cache.TryGetValue(cacheKey, out List<ProductDto>? products))
    {
        var list = await repo.GetAllAsync(ct);
        products = list.Select(p => new ProductDto
        {
            Id = p.Id,
            Code = p.Code,
            Name = p.Name,
            Price = p.Price,
            Stock = p.Stock
        }).ToList();

        cache.Set(cacheKey, products, new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(2),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        });
    }

    return Results.Ok(products);
});

app.MapPost("/api/orders", async (
    CreateOrderDto dto,
    IReadRepository<OrderLine> orderLineRepository,
    IReadRepository<Product> productRepository,
    IOrderService service,
    CancellationToken ct) =>
{
    try
    {
        var order = await service.CreateOrderAsync(dto, ct);
        var orderLines = await orderLineRepository.FindsAsync(x => x.OrderId == order.Id, ct);

        if (!orderLines.Any())
            return Results.BadRequest(new { Message = "Order has no lines" });

        decimal total = 0;
        foreach (var line in orderLines)
        {
            var product = await productRepository.FindAsync(line.ProductId, ct);
            if (product is null)
                throw new DomainException("Product Not Found", HttpStatusCode.BadRequest);

            total += product.Price * line.Quantity;
        }

        var orderDto = new OrderDto
        {
            Id = order.Id,
            Total = total
        };

        return Results.Created($"/api/orders/{order.Id}", orderDto);
    }
    catch (DomainException ex)
    {
        return Results.Problem(statusCode: (int)ex.StatusCode, title: ex.Message);
    }
}).RequireRateLimiting("orders");

var run = app.RunAsync();

await run;

