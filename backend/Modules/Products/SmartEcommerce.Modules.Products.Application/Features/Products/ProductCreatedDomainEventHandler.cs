namespace SmartEcommerce.Modules.Products.Application.Features.Products;

public sealed class ProductCreatedDomainEventHandler(IEventBus eventBus)
    : IDomainEventHandler<ProductCreatedDomainEvent>
{
    public Task HandleAsync(ProductCreatedDomainEvent domainEvent,
                            CancellationToken cancellationToken = default) =>
        eventBus.PublishAsync(
            new ProductCreatedIntegrationEvent(
                domainEvent.ProductId,
                domainEvent.Name,
                domainEvent.Sku,
                domainEvent.Price),
            cancellationToken);
}
