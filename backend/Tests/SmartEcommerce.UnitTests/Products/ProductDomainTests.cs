using SmartEcommerce.Modules.Products.Domain.Products;
using Xunit;

namespace SmartEcommerce.UnitTests.Products;

public sealed class ProductDomainTests
{
    [Fact]
    public void Create_ShouldNormalizeFieldsAndRaiseDomainEvent()
    {
        var now = DateTimeOffset.UtcNow;

        var result = Product.Create("  Laptop Pro  ", " lap-001 ", " High-end laptop ", 1999.99m, 10, now);

        Assert.True(result.IsSuccess);
        Assert.Equal("Laptop Pro", result.Value.Name);
        Assert.Equal("LAP-001", result.Value.Sku);
        Assert.Equal("High-end laptop", result.Value.Description);
        Assert.Equal(1999.99m, result.Value.Price);
        Assert.Equal(10, result.Value.StockQuantity);
        Assert.True(result.Value.IsActive);
        Assert.Single(result.Value.DomainEvents);
        Assert.IsType<ProductCreatedDomainEvent>(result.Value.DomainEvents.First());
    }

    [Fact]
    public void Create_ShouldFail_WhenPriceIsNegative()
    {
        var result = Product.Create("Phone", "PH-01", null, -5m, 1, DateTimeOffset.UtcNow);

        Assert.True(result.IsFailure);
        Assert.Equal(ProductErrors.InvalidPrice, result.Error);
    }
}
