using SmartEcommerce.Common.Domain.Results;

namespace SmartEcommerce.Modules.Products.Domain.Products;

public static class ProductErrors
{
    public static Error NotFound(Guid productId) =>
        Error.NotFound("Products.NotFound", $"Product with ID '{productId}' was not found.");

    public static Error DuplicateSku(string sku) =>
        Error.Conflict("Products.DuplicateSku", $"Product with SKU '{sku}' already exists.");

    public static readonly Error InvalidName =
        Error.Validation("Products.InvalidName", "Product name is required.");

    public static readonly Error InvalidSku =
        Error.Validation("Products.InvalidSku", "Product SKU is required.");

    public static readonly Error InvalidPrice =
        Error.Validation("Products.InvalidPrice", "Product price must be greater than or equal to zero.");

    public static readonly Error InvalidStockQuantity =
        Error.Validation("Products.InvalidStockQuantity", "Product stock quantity cannot be negative.");
}
