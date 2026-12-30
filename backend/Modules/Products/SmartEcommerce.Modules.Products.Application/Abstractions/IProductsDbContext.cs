namespace SmartEcommerce.Modules.Products.Application.Abstractions;

public interface IProductsDbContext
{
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
