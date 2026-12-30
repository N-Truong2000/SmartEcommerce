namespace SmartEcommerce.Common.Infrastructure.EventBus;

internal sealed class WolverineEventBus(IMessageBus bus) : IEventBus
{
    public Task PublishAsync<TIntegrationEvent>(TIntegrationEvent integrationEvent,
                                                CancellationToken cancellationToken = default)
        where TIntegrationEvent : IIntegrationEvent =>
        bus.PublishAsync(integrationEvent).AsTask();
}
