using Microsoft.EntityFrameworkCore;
using SmartEcommerce.Modules.Products.Application.Abstractions;
using SmartEcommerce.Modules.Products.Contracts;

namespace SmartEcommerce.Modules.Products.Infrastructure.PublicApi;

internal sealed class ProductsModuleApi(IProductsDbContext dbContext) : IProductsModuleApi
{
    public async Task<ProductContract?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Products
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProductContract(
                p.Id,
                p.Name,
                p.Sku,
                p.Price,
                p.StockQuantity,
                p.IsActive))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
