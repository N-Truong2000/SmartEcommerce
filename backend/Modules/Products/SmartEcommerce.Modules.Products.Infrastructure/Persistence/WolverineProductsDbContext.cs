namespace SmartEcommerce.Modules.Products.Infrastructure.Persistence;

internal sealed class WolverineProductsDbContext(ProductsDbContext dbContext,
                                                 IServiceProvider serviceProvider) : IProductsDbContext
{
    public DbSet<Product> Products => dbContext.Products;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        WolverineOutboxSaveHelper.SaveChangesAndPublishDomainEventsAsync(
            dbContext,
            serviceProvider,
            cancellationToken);
}
