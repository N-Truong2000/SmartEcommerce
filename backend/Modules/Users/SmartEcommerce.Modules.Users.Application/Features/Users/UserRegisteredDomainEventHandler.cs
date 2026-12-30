namespace SmartEcommerce.Modules.Users.Application.Features.Users;

public sealed class UserRegisteredDomainEventHandler(IEventBus eventBus)
    : IDomainEventHandler<UserRegisteredDomainEvent>
{
    public Task HandleAsync(UserRegisteredDomainEvent domainEvent,
                            CancellationToken cancellationToken = default) =>
        eventBus.PublishAsync(
            new UserRegisteredIntegrationEvent(
                domainEvent.UserId,
                domainEvent.IdentityId,
                domainEvent.Email,
                domainEvent.FirstName,
                domainEvent.LastName),
            cancellationToken);
}
