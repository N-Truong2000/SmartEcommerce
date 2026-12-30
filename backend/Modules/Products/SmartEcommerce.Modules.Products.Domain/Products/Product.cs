namespace SmartEcommerce.Modules.Products.Domain.Products;

public sealed class Product : BaseEntity
{
    private Product()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static Result<Product> Create(string name,
                                         string sku,
                                         string? description,
                                         decimal price,
                                         int stockQuantity,
                                         DateTimeOffset createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return ProductErrors.InvalidName;
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            return ProductErrors.InvalidSku;
        }

        if (price < 0)
        {
            return ProductErrors.InvalidPrice;
        }

        if (stockQuantity < 0)
        {
            return ProductErrors.InvalidStockQuantity;
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Sku = sku.NormalizeUpper(),
            Description = description?.Trim(),
            Price = price,
            StockQuantity = stockQuantity,
            IsActive = true,
            CreatedAtUtc = createdAtUtc
        };

        product.Raise(new ProductCreatedDomainEvent(product.Id, product.Name, product.Sku, product.Price));
        return product;
    }

    public Result Update(string name,
                         string? description,
                         decimal price,
                         int stockQuantity,
                         bool isActive,
                         DateTimeOffset updatedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure(ProductErrors.InvalidName);
        }

        if (price < 0)
        {
            return Result.Failure(ProductErrors.InvalidPrice);
        }

        if (stockQuantity < 0)
        {
            return Result.Failure(ProductErrors.InvalidStockQuantity);
        }

        Name = name.Trim();
        Description = description?.Trim();
        Price = price;
        StockQuantity = stockQuantity;
        IsActive = isActive;
        UpdatedAtUtc = updatedAtUtc;

        return Result.Success();
    }
}
