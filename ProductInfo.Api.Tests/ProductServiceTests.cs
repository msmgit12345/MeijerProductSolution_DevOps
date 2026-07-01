using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using ProductInfo.Api.Repositories;
using ProductInfo.Api.Services;

namespace ProductInfo.Api.Tests;

public sealed class ProductServiceTests
{
    [Fact]
    public async Task GetProductsAsync_ReturnsProducts_AndCachesList()
    {
        var repository = new CountingProductRepository();
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var service = new ProductService(repository, cache, NullLogger<ProductService>.Instance);

        var first = await service.GetProductsAsync();
        var second = await service.GetProductsAsync();

        Assert.Single(first);
        Assert.Single(second);
        Assert.Equal("Bananas", first[0].Title);
        Assert.Equal(1, repository.GetProductsCallCount);
    }

    [Fact]
    public async Task GetProductDetailAsync_DelegatesToRepository()
    {
        var repository = new CountingProductRepository();
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var service = new ProductService(repository, cache, NullLogger<ProductService>.Instance);

        var product = await service.GetProductDetailAsync(0);

        Assert.NotNull(product);
        Assert.Equal("$0.59/lb", product!.Price);
        Assert.Equal(1, repository.GetProductDetailCallCount);
    }

    private sealed class CountingProductRepository : IProductRepository
    {
        public int GetProductsCallCount { get; private set; }
        public int GetProductDetailCallCount { get; private set; }

        public Task<IReadOnlyList<ProductSummaryDto>> GetProductsAsync()
        {
            GetProductsCallCount++;
            IReadOnlyList<ProductSummaryDto> products = new[]
            {
                new ProductSummaryDto
                {
                    Id = 0,
                    Title = "Bananas",
                    Summary = "Fresh bananas, perfect for a healthy snack.",
                    ImageUrl = "https://example.com/banana.png"
                }
            };

            return Task.FromResult(products);
        }

        public Task<ProductDetailDto?> GetProductDetailAsync(int id)
        {
            GetProductDetailCallCount++;
            ProductDetailDto? product = id == 0
                ? new ProductDetailDto
                {
                    Id = 0,
                    Title = "Bananas",
                    Summary = "Fresh bananas, perfect for a healthy snack.",
                    Description = "Fresh bananas, perfect for a healthy snack. Rich in potassium and vitamins.",
                    Price = "$0.59/lb",
                    ImageUrl = "https://example.com/banana.png"
                }
                : null;

            return Task.FromResult(product);
        }
    }
}
