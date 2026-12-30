namespace SmartEcommerce.Modules.Products.Application.Features.Products;

public sealed record DeleteProductCommand(Guid Id) : ICommand;

<<<<<<< HEAD
public sealed class DeleteProductCommandHandler(
    IProductsDbContext dbContext,
    ICacheService cacheService) : ICommandHandler<DeleteProductCommand>
{
    public async Task<Result> Handle(
        DeleteProductCommand request,
        CancellationToken cancellationToken)
=======
public sealed class DeleteProductCommandHandler(IProductsDbContext dbContext,
                                                ICacheService cacheService) : ICommandHandler<DeleteProductCommand>
{
    public async Task<Result> Handle(DeleteProductCommand request,
                                     CancellationToken cancellationToken)
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure(ProductErrors.NotFound(request.Id));
        }

        dbContext.Products.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync(ProductMapping.ProductListCacheKey, cancellationToken);
        await cacheService.RemoveAsync(ProductMapping.ProductByIdCacheKey(request.Id), cancellationToken);

        return Result.Success();
    }
}
