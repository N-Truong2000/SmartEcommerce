using Microsoft.EntityFrameworkCore;
using NSubstitute;
using SmartEcommerce.Common.Application.Caching;
using SmartEcommerce.Common.Application.Clock;
using SmartEcommerce.Common.Application.EventBus;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Modules.Products.Application.Features.Products;
using SmartEcommerce.Modules.Products.Contracts.Events;
using SmartEcommerce.Modules.Products.Infrastructure.Persistence;
using Xunit;

namespace SmartEcommerce.UnitTests.Products;

public sealed class ProductServiceTests
{
    private static ProductsDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ProductsDbContext>()
            .UseInMemoryDatabase($"products-unit-{Guid.NewGuid()}")
            .Options;

        return new ProductsDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_ShouldPersistProductAndPublishIntegrationEvent()
    {
        await using var dbContext = CreateDbContext();
        var cacheService = Substitute.For<ICacheService>();
        var eventBus = Substitute.For<IEventBus>();
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

        var service = new ProductService(dbContext, cacheService, eventBus, clock);
        var request = new CreateProductRequest("Mechanical Keyboard", "kb-01", "75% layout", 120m, 15);

        var result = await service.CreateAsync(request);

        Assert.True(result.IsSuccess);
        Assert.Equal("KB-01", result.Value.Sku);
        Assert.Equal(1, await dbContext.Products.CountAsync());
        await eventBus.Received(1).PublishAsync(
            Arg.Is<ProductCreatedIntegrationEvent>(e => e.Sku == "KB-01" && e.ProductId == result.Value.Id),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnConflict_WhenSkuAlreadyExists()
    {
        await using var dbContext = CreateDbContext();
        var cacheService = Substitute.For<ICacheService>();
        var eventBus = Substitute.For<IEventBus>();
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

        var service = new ProductService(dbContext, cacheService, eventBus, clock);
        var request = new CreateProductRequest("Mouse", "MS-01", null, 50m, 5);

        var first = await service.CreateAsync(request);
        var duplicate = await service.CreateAsync(request);

        Assert.True(first.IsSuccess);
        Assert.True(duplicate.IsFailure);
        Assert.Equal(ErrorType.Conflict, duplicate.Error.Type);
    }
}
