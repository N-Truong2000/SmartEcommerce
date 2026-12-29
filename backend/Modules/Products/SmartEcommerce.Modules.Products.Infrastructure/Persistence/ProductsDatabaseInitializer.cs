using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SmartEcommerce.Modules.Products.Domain.Products;

namespace SmartEcommerce.Modules.Products.Infrastructure.Persistence;

public static class ProductsDatabaseInitializer
{
    public static async Task InitializeProductsDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetService<ProductsDbContext>();
        if (dbContext is null || !dbContext.Database.IsRelational())
        {
            return;
        }

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(ProductsDatabaseInitializer));

        logger.LogInformation("Applying Products database migrations...");
        await dbContext.Database.MigrateAsync(cancellationToken);

        if (await dbContext.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        var seedProducts = new[]
        {
            Product.Create(
                "Mechanical Keyboard Pro",
                "KB-MECH-001",
                "Hot-swappable wireless mechanical keyboard with tactile switches.",
                149.99m,
                50,
                now),
            Product.Create(
                "Ergonomic Wireless Mouse",
                "MS-ERGO-002",
                "Precision optical sensor with adjustable DPI and USB-C fast charging.",
                79.99m,
                80,
                now),
            Product.Create(
                "27-inch 4K IPS Monitor",
                "MN-4K27-003",
                "Ultra-sharp 4K display with 99% sRGB color accuracy and USB-C hub.",
                449.00m,
                25,
                now),
            Product.Create(
                "USB-C 8-in-1 Hub",
                "HB-USBC-004",
                "Compact adapter with HDMI 4K, Ethernet, SD reader, and 100W PD.",
                49.50m,
                120,
                now)
        };

        var validProducts = seedProducts
            .Where(r => r.IsSuccess)
            .Select(r =>
            {
                r.Value.ClearDomainEvents();
                return r.Value;
            })
            .ToList();

        dbContext.Products.AddRange(validProducts);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} sample products.", validProducts.Count);
    }
}
