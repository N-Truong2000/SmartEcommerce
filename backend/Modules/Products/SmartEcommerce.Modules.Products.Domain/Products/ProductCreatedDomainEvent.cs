namespace SmartEcommerce.Modules.Products.Domain.Products;

public sealed record ProductCreatedDomainEvent(Guid ProductId,
                                               string Name,
                                               string Sku,
                                               decimal Price) : DomainEvent;
