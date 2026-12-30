namespace SmartEcommerce.Modules.Products.Contracts.Events;

public sealed record ProductCreatedIntegrationEvent(Guid ProductId,
                                                    string Name,
                                                    string Sku,
                                                    decimal Price) : IntegrationEvent;
