using Microsoft.EntityFrameworkCore;
using SmartEcommerce.Common.Application.Caching;
using SmartEcommerce.Common.Application.Clock;
using SmartEcommerce.Common.Application.EventBus;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Modules.Products.Application.Abstractions;
using SmartEcommerce.Modules.Products.Contracts.Events;
using SmartEcommerce.Modules.Products.Domain.Products;

namespace SmartEcommerce.Modules.Products.Application.Features.Products;

public sealed class ProductService(
    IProductsDbContext dbContext,
    ICacheService cacheService,
    IEventBus eventBus,
    IDateTimeProvider dateTimeProvider) : IProductService
{
    private const string ProductListCacheKey = "products:all";
    private static string ProductByIdCacheKey(Guid id) => $"products:{id}";

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var cached = await cacheService.GetAsync<List<ProductResponse>>(ProductListCacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var products = await dbContext.Products
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAtUtc)
            .Select(p => MapToResponse(p))
            .ToListAsync(cancellationToken);

        await cacheService.SetAsync(ProductListCacheKey, products, TimeSpan.FromMinutes(5), cancellationToken);
        return products;
    }

    public async Task<Result<ProductResponse>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cacheKey = ProductByIdCacheKey(id);
        var cached = await cacheService.GetAsync<ProductResponse>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var product = await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound(id);
        }

        var response = MapToResponse(product);
        await cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(5), cancellationToken);
        return response;
    }

    public async Task<Result<ProductResponse>> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedSku = request.Sku.Trim().ToUpperInvariant();
        var skuExists = await dbContext.Products
            .AsNoTracking()
            .AnyAsync(p => p.Sku == normalizedSku, cancellationToken);

        if (skuExists)
        {
            return ProductErrors.DuplicateSku(normalizedSku);
        }

        var productResult = Product.Create(
            request.Name,
            normalizedSku,
            request.Description,
            request.Price,
            request.StockQuantity,
            dateTimeProvider.UtcNow);

        if (productResult.IsFailure)
        {
            return productResult.Error;
        }

        var product = productResult.Value;
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync(ProductListCacheKey, cancellationToken);

        await eventBus.PublishAsync(
            new ProductCreatedIntegrationEvent(product.Id, product.Name, product.Sku, product.Price),
            cancellationToken);

        return MapToResponse(product);
    }

    public async Task<Result<ProductResponse>> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return ProductErrors.NotFound(id);
        }

        var updateResult = product.Update(
            request.Name,
            request.Description,
            request.Price,
            request.StockQuantity,
            request.IsActive,
            dateTimeProvider.UtcNow);

        if (updateResult.IsFailure)
        {
            return updateResult.Error;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync(ProductListCacheKey, cancellationToken);
        await cacheService.RemoveAsync(ProductByIdCacheKey(id), cancellationToken);

        return MapToResponse(product);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return Result.Failure(ProductErrors.NotFound(id));
        }

        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync(ProductListCacheKey, cancellationToken);
        await cacheService.RemoveAsync(ProductByIdCacheKey(id), cancellationToken);

        return Result.Success();
    }

    private static ProductResponse MapToResponse(Product product) => new(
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
