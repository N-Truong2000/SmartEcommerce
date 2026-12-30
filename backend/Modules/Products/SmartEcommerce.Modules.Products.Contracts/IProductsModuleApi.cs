namespace SmartEcommerce.Modules.Products.Contracts;

public sealed record ProductContract(Guid Id,
                                     string Name,
                                     string Sku,
                                     decimal Price,
                                     int StockQuantity,
                                     bool IsActive);

public interface IProductsModuleApi
{
    Task<ProductContract?> GetProductByIdAsync(Guid id,
                                               CancellationToken cancellationToken = default);
}
