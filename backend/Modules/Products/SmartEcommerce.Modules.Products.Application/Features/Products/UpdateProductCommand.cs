namespace SmartEcommerce.Modules.Products.Application.Features.Products;

public sealed record UpdateProductCommand(Guid Id,
                                          string Name,
                                          string? Description,
                                          decimal Price,
                                          int StockQuantity,
                                          bool IsActive) : ICommand<ProductResponse>;

public sealed class UpdateProductCommandHandler(IProductsDbContext dbContext,
                                                ICacheService cacheService,
                                                IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateProductCommand, ProductResponse>
{
    public async Task<Result<ProductResponse>> Handle(UpdateProductCommand request,
                                                      CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
        if (product is null)
        {
            return ProductErrors.NotFound(request.Id);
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
        await cacheService.RemoveAsync(ProductMapping.ProductListCacheKey, cancellationToken);
        await cacheService.RemoveAsync(ProductMapping.ProductByIdCacheKey(request.Id), cancellationToken);

        return product.ToResponse();
    }
}
