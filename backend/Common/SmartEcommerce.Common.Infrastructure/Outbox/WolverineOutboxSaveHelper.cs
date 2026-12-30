namespace SmartEcommerce.Common.Infrastructure.Outbox;

public static class WolverineOutboxSaveHelper
{
    public static async Task<int> SaveChangesAndPublishDomainEventsAsync(DbContext dbContext,
                                                                        IServiceProvider serviceProvider,
                                                                        CancellationToken cancellationToken = default)
    {
        var domainEvents = dbContext.ChangeTracker
            .Entries<BaseEntity>()
            .Select(entry => entry.Entity)
            .SelectMany(entity =>
            {
                if (entity.DomainEvents.Count == 0)
                {
                    return [];
                }

                var events = entity.DomainEvents.ToList();
                entity.ClearDomainEvents();
                return events;
            })
            .ToList();

        if (domainEvents.Count == 0)
        {
            return await dbContext.SaveChangesAsync(cancellationToken);
        }

        if (dbContext.Database.IsRelational())
        {
            var outbox = serviceProvider.GetService<IDbContextOutbox>();
            if (outbox is not null)
            {
                outbox.Enroll(dbContext);

                foreach (var domainEvent in domainEvents)
                {
                    await outbox.PublishAsync(domainEvent);
                }

                await outbox.SaveChangesAndFlushMessagesAsync(cancellationToken);
                return domainEvents.Count;
            }
        }

        var saved = await dbContext.SaveChangesAsync(cancellationToken);

        var messageBus = serviceProvider.GetService<IMessageBus>();
        if (messageBus is not null)
        {
            foreach (var domainEvent in domainEvents)
            {
                await messageBus.PublishAsync(domainEvent);
            }
        }

        return saved;
    }
}
