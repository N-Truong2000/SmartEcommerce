using Microsoft.EntityFrameworkCore;
using SmartEcommerce.Application.Abstractions.Caching;
using SmartEcommerce.Application.Abstractions.Persistence;
using SmartEcommerce.Domain.Entities;

namespace SmartEcommerce.Application.Features.Products;

public sealed class ProductService(
    IApplicationDbContext dbContext,
    ICacheService cacheService) : IProductService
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

    public async Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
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
            return null;
        }

        var response = MapToResponse(product);
        await cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(5), cancellationToken);
        return response;
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = new Product
        {
            Name = request.Name.Trim(),
            Sku = request.Sku.Trim().ToUpperInvariant(),
            Description = request.Description?.Trim(),
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            IsActive = true
        };

        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync(ProductListCacheKey, cancellationToken);

        return MapToResponse(product);
    }

    public async Task<ProductResponse?> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return null;
        }

        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.IsActive = request.IsActive;
        product.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync(ProductListCacheKey, cancellationToken);
        await cacheService.RemoveAsync(ProductByIdCacheKey(id), cancellationToken);

        return MapToResponse(product);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return false;
        }

        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync(ProductListCacheKey, cancellationToken);
        await cacheService.RemoveAsync(ProductByIdCacheKey(id), cancellationToken);

        return true;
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
