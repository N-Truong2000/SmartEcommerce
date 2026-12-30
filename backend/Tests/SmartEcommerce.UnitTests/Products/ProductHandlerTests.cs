namespace SmartEcommerce.UnitTests.Products;

public sealed class ProductHandlerTests
{
    private static ProductsDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ProductsDbContext>()
            .UseInMemoryDatabase($"products-unit-{Guid.NewGuid()}")
            .Options;

        return new ProductsDbContext(options);
    }

    [Fact]
    public async Task CreateProductCommandHandler_ShouldPersistProductAndPublishIntegrationEvent()
    {
        await using var dbContext = CreateDbContext();
        var cacheService = Substitute.For<ICacheService>();
        var eventBus = Substitute.For<IEventBus>();
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

        var handler = new CreateProductCommandHandler(dbContext, cacheService, eventBus, clock);
        var command = new CreateProductCommand("Mechanical Keyboard", "kb-01", "75% layout", 120m, 15);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("KB-01", result.Value.Sku);
        Assert.Equal(1, await dbContext.Products.CountAsync());
        await eventBus.Received(1).PublishAsync(
            Arg.Is<ProductCreatedIntegrationEvent>(e => e.Sku == "KB-01" && e.ProductId == result.Value.Id),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateProductCommandHandler_ShouldReturnConflict_WhenSkuAlreadyExists()
    {
        await using var dbContext = CreateDbContext();
        var cacheService = Substitute.For<ICacheService>();
        var eventBus = Substitute.For<IEventBus>();
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

        var handler = new CreateProductCommandHandler(dbContext, cacheService, eventBus, clock);
        var command = new CreateProductCommand("Mouse", "MS-01", null, 50m, 5);

        var first = await handler.Handle(command, CancellationToken.None);
        var duplicate = await handler.Handle(command, CancellationToken.None);

        Assert.True(first.IsSuccess);
        Assert.True(duplicate.IsFailure);
        Assert.Equal(ErrorType.Conflict, duplicate.Error.Type);
    }
}
