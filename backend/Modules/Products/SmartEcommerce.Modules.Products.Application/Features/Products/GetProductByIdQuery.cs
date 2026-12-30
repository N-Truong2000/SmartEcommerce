namespace SmartEcommerce.Modules.Products.Application.Features.Products;

public sealed record GetProductByIdQuery(Guid Id) : IQuery<ProductResponse>;

<<<<<<< HEAD
public sealed class GetProductByIdQueryHandler(
    IProductsDbContext dbContext,
    ICacheService cacheService) : IQueryHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<Result<ProductResponse>> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
=======
public sealed class GetProductByIdQueryHandler(IProductsDbContext dbContext,
                                               ICacheService cacheService) : IQueryHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery request,
                                                      CancellationToken cancellationToken)
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        var cacheKey = ProductMapping.ProductByIdCacheKey(request.Id);
        var cached = await cacheService.GetAsync<ProductResponse>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var product = await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound(request.Id);
        }

        var response = product.ToResponse();
        await cacheService.SetAsync(cacheKey, response, TimeSpan.FromMinutes(5), cancellationToken);
        return response;
    }
}
