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
<<<<<<< HEAD
    public async Task CreateProductCommandHandler_ShouldPersistProductAndPublishIntegrationEvent()
=======
    public async Task CreateProductCommandHandler_ShouldPersistProductAndRaiseDomainEvent()
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        await using var dbContext = CreateDbContext();
        var cacheService = Substitute.For<ICacheService>();
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

<<<<<<< HEAD
        var handler = new CreateProductCommandHandler(dbContext, cacheService, eventBus, clock);
=======
        var handler = new CreateProductCommandHandler(dbContext, cacheService, clock);
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
        var command = new CreateProductCommand("Mechanical Keyboard", "kb-01", "75% layout", 120m, 15);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("KB-01", result.Value.Sku);
        Assert.Equal(1, await dbContext.Products.CountAsync());

        var persisted = await dbContext.Products.SingleAsync();
        Assert.Single(persisted.DomainEvents);
        var domainEvent = Assert.IsType<ProductCreatedDomainEvent>(persisted.DomainEvents.First());
        Assert.Equal("KB-01", domainEvent.Sku);
    }

    [Fact]
    public async Task CreateProductCommandHandler_ShouldReturnConflict_WhenSkuAlreadyExists()
    {
        await using var dbContext = CreateDbContext();
        var cacheService = Substitute.For<ICacheService>();
        var clock = Substitute.For<IDateTimeProvider>();
        clock.UtcNow.Returns(DateTimeOffset.UtcNow);

<<<<<<< HEAD
        var handler = new CreateProductCommandHandler(dbContext, cacheService, eventBus, clock);
=======
        var handler = new CreateProductCommandHandler(dbContext, cacheService, clock);
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
        var command = new CreateProductCommand("Mouse", "MS-01", null, 50m, 5);

        var first = await handler.Handle(command, CancellationToken.None);
        var duplicate = await handler.Handle(command, CancellationToken.None);

        Assert.True(first.IsSuccess);
        Assert.True(duplicate.IsFailure);
        Assert.Equal(ErrorType.Conflict, duplicate.Error.Type);
    }
}
