namespace SmartEcommerce.Modules.Products.Application.Features.Products;

internal static class ProductMapping
{
    public const string ProductListCacheKey = "products:all";

    public static string ProductByIdCacheKey(Guid id) => $"products:{id}";

    public static ProductResponse ToResponse(this Product product) => new(
        product.Id,
        product.Name,
        product.Sku,
        product.Description,
        product.Price,
        product.StockQuantity,
        product.IsActive,
        product.CreatedAtUtc,
        product.UpdatedAtUtc);
}
