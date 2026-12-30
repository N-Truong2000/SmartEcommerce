namespace SmartEcommerce.Modules.Products.Application.Features.Products;

public sealed record GetProductsQuery() : IQuery<IReadOnlyList<ProductResponse>>;

<<<<<<< HEAD
public sealed class GetProductsQueryHandler(
    IProductsDbContext dbContext,
    ICacheService cacheService) : IQueryHandler<GetProductsQuery, IReadOnlyList<ProductResponse>>
{
    public async Task<Result<IReadOnlyList<ProductResponse>>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
=======
public sealed class GetProductsQueryHandler(IProductsDbContext dbContext,
                                            ICacheService cacheService) : IQueryHandler<GetProductsQuery, IReadOnlyList<ProductResponse>>
{
    public async Task<Result<IReadOnlyList<ProductResponse>>> Handle(GetProductsQuery request,
                                                                     CancellationToken cancellationToken)
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        var cached = await cacheService.GetAsync<List<ProductResponse>>(
            ProductMapping.ProductListCacheKey,
            cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var products = await dbContext.Products
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAtUtc)
            .Select(p => new ProductResponse(
                p.Id,
                p.Name,
                p.Sku,
                p.Description,
                p.Price,
                p.StockQuantity,
                p.IsActive,
                p.CreatedAtUtc,
                p.UpdatedAtUtc))
            .ToListAsync(cancellationToken);

        await cacheService.SetAsync(
            ProductMapping.ProductListCacheKey,
            products,
            TimeSpan.FromMinutes(5),
            cancellationToken);

        return products;
    }
}
