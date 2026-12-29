using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SmartEcommerce.Modules.Users.Domain.Users;

namespace SmartEcommerce.Modules.Users.Infrastructure.Persistence;

public static class UsersDatabaseInitializer
{
    public static async Task InitializeUsersDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetService<UsersDbContext>();
        if (dbContext is null || !dbContext.Database.IsRelational())
        {
            return;
        }

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(UsersDatabaseInitializer));

        logger.LogInformation("Applying Users database migrations...");
        await dbContext.Database.MigrateAsync(cancellationToken);

        if (await dbContext.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        var seedUsers = new[]
        {
            User.Create("seed-admin-001", "admin@smartecommerce.local", "System", "Admin", now),
            User.Create("seed-customer-001", "customer@smartecommerce.local", "Demo", "Customer", now)
        };

        var validUsers = seedUsers
            .Where(r => r.IsSuccess)
            .Select(r =>
            {
                r.Value.ClearDomainEvents();
                return r.Value;
            })
            .ToList();

        dbContext.Users.AddRange(validUsers);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} sample users.", validUsers.Count);
    }
}
