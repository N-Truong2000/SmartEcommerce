namespace SmartEcommerce.Modules.Users.Infrastructure.Persistence;

internal sealed class WolverineUsersDbContext(UsersDbContext dbContext,
                                              IServiceProvider serviceProvider) : IUsersDbContext
{
    public DbSet<User> Users => dbContext.Users;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        WolverineOutboxSaveHelper.SaveChangesAndPublishDomainEventsAsync(
            dbContext,
            serviceProvider,
            cancellationToken);
}
