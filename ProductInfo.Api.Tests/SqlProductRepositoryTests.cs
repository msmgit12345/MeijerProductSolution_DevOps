using Microsoft.EntityFrameworkCore;
using ProductInfo.Api.Data;
using ProductInfo.Api.Models;
using ProductInfo.Api.Repositories;

namespace ProductInfo.Api.Tests;

public sealed class SqlProductRepositoryTests
{
    [Fact]
    public async Task GetProductsAsync_ReturnsSummaries_FromDatabase()
    {
        await using var dbContext = CreateDbContext();
        await SeedAsync(dbContext);
        var repository = new SqlProductRepository(dbContext);

        var products = await repository.GetProductsAsync();

        Assert.NotEmpty(products);
        Assert.Contains(products, product => product.Id == 0 && product.Title == "Bananas");
    }

    [Fact]
    public async Task GetProductDetailAsync_ReturnsDetail_FromDatabase()
    {
        await using var dbContext = CreateDbContext();
        await SeedAsync(dbContext);
        var repository = new SqlProductRepository(dbContext);

        var product = await repository.GetProductDetailAsync(0);

        Assert.NotNull(product);
        Assert.Equal("Bananas", product!.Title);
        Assert.Equal("$0.59/lb", product!.Price);
    }

    private static ProductDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ProductDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ProductDbContext(options);
    }

    private static async Task SeedAsync(ProductDbContext dbContext)
    {
        dbContext.Products.Add(new Product
        {
            Id = 0,
            Title = "Bananas",
            Summary = "Fresh bananas, perfect for a healthy snack.",
            Description = "Fresh bananas, perfect for a healthy snack. Rich in potassium and vitamins.",
            Price = "$0.59/lb",
            ImageUrl = "https://example.com/banana.png"
        });

        await dbContext.SaveChangesAsync();
    }
}
