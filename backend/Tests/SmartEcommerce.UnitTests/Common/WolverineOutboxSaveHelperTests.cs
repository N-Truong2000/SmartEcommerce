namespace SmartEcommerce.UnitTests.Common;

public sealed class WolverineOutboxSaveHelperTests
{
    private static ProductsDbContext CreateProductsDbContext()
    {
        var options = new DbContextOptionsBuilder<ProductsDbContext>()
            .UseInMemoryDatabase($"wolverine-outbox-unit-{Guid.NewGuid()}")
            .Options;

        return new ProductsDbContext(options);
    }

    [Fact]
    public async Task SaveChangesAndPublishDomainEventsAsync_ShouldPersistEntityClearDomainEventsAndPublishViaMessageBus()
    {
        await using var dbContext = CreateProductsDbContext();
        var messageBus = Substitute.For<IMessageBus>();

        var services = new ServiceCollection();
        services.AddSingleton(messageBus);
        await using var serviceProvider = services.BuildServiceProvider();

        var product = Product.Create("Mechanical Keyboard", "kb-wolv", "75% layout", 120m, 15, DateTimeOffset.UtcNow).Value;
        dbContext.Products.Add(product);

        await WolverineOutboxSaveHelper.SaveChangesAndPublishDomainEventsAsync(
            dbContext,
            serviceProvider,
            CancellationToken.None);

        Assert.Equal(1, await dbContext.Products.CountAsync());
        Assert.Empty(product.DomainEvents);
        await messageBus.Received(1).PublishAsync(
            Arg.Is<object>(e => e is ProductCreatedDomainEvent && ((ProductCreatedDomainEvent)e).Sku == "KB-WOLV"));
    }

    [Fact]
    public async Task ProductCreatedDomainEventHandler_ShouldPublishIntegrationEvent()
    {
        var eventBus = Substitute.For<IEventBus>();
        var handler = new ProductCreatedDomainEventHandler(eventBus);
        var productId = Guid.NewGuid();
        var domainEvent = new ProductCreatedDomainEvent(productId, "Keyboard", "KB-01", 99m);

        await handler.HandleAsync(domainEvent, CancellationToken.None);

        await eventBus.Received(1).PublishAsync(
            Arg.Is<ProductCreatedIntegrationEvent>(e =>
                e.ProductId == productId &&
                e.Name == "Keyboard" &&
                e.Sku == "KB-01" &&
                e.Price == 99m),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UserRegisteredDomainEventHandler_ShouldPublishIntegrationEvent()
    {
        var eventBus = Substitute.For<IEventBus>();
        var handler = new UserRegisteredDomainEventHandler(eventBus);
        var userId = Guid.NewGuid();
        var domainEvent = new UserRegisteredDomainEvent(userId, "kc-123", "alice@example.com", "Alice", "Tran");

        await handler.HandleAsync(domainEvent, CancellationToken.None);

        await eventBus.Received(1).PublishAsync(
            Arg.Is<UserRegisteredIntegrationEvent>(e =>
                e.UserId == userId &&
                e.IdentityId == "kc-123" &&
                e.Email == "alice@example.com" &&
                e.FirstName == "Alice" &&
                e.LastName == "Tran"),
            Arg.Any<CancellationToken>());
    }
}
