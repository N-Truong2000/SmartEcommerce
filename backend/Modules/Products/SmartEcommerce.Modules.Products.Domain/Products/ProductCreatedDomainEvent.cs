using SmartEcommerce.Common.Domain.Events;

namespace SmartEcommerce.Modules.Products.Domain.Products;

public sealed record ProductCreatedDomainEvent(Guid ProductId, string Sku) : DomainEvent;
