namespace SmartEcommerce.Common.Application.EventBus;

public interface IIntegrationEvent
{
    Guid Id { get; }
    DateTimeOffset OccurredOnUtc { get; }
}

public abstract record IntegrationEvent(Guid Id,
                                        DateTimeOffset OccurredOnUtc) : IIntegrationEvent
{
    protected IntegrationEvent()
        : this(Guid.NewGuid(), DateTimeOffset.UtcNow)
    {
    }
}
