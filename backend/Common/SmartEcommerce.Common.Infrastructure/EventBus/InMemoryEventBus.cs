using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SmartEcommerce.Common.Application.EventBus;

namespace SmartEcommerce.Common.Infrastructure.EventBus;

internal sealed class InMemoryEventBus(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<InMemoryEventBus> logger) : IEventBus
{
    public async Task PublishAsync<TIntegrationEvent>(
        TIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
        where TIntegrationEvent : IIntegrationEvent
    {
        using var scope = serviceScopeFactory.CreateScope();
        var handlers = scope.ServiceProvider
            .GetServices<IIntegrationEventHandler<TIntegrationEvent>>();

        foreach (var handler in handlers)
        {
            logger.LogDebug(
                "Dispatching integration event {EventType} ({EventId}) to {HandlerType}",
                typeof(TIntegrationEvent).Name,
                integrationEvent.Id,
                handler.GetType().Name);

            await handler.HandleAsync(integrationEvent, cancellationToken);
        }
    }
}
