namespace SmartEcommerce.Modules.Products.Application.Features.Products;

<<<<<<< HEAD
public sealed record CreateProductCommand(
    string Name,
    string Sku,
    string? Description,
    decimal Price,
    int StockQuantity) : ICommand<ProductResponse>;

public sealed class CreateProductCommandHandler(
    IProductsDbContext dbContext,
    ICacheService cacheService,
    IEventBus eventBus,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateProductCommand, ProductResponse>
{
    public async Task<Result<ProductResponse>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var normalizedSku = request.Sku.Trim().ToUpperInvariant();
=======
public sealed record CreateProductCommand(string Name,
                                          string Sku,
                                          string? Description,
                                          decimal Price,
                                          int StockQuantity) : ICommand<ProductResponse>;

public sealed class CreateProductCommandHandler(IProductsDbContext dbContext,
                                                ICacheService cacheService,
                                                IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateProductCommand, ProductResponse>
{
    public async Task<Result<ProductResponse>> Handle(CreateProductCommand request,
                                                      CancellationToken cancellationToken)
    {
        var normalizedSku = request.Sku.NormalizeUpper();
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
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
        await cacheService.RemoveAsync(ProductMapping.ProductListCacheKey, cancellationToken);

<<<<<<< HEAD
        await eventBus.PublishAsync(
            new ProductCreatedIntegrationEvent(product.Id, product.Name, product.Sku, product.Price),
            cancellationToken);

=======
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
        return product.ToResponse();
    }
}
