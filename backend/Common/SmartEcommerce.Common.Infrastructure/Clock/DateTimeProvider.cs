using SmartEcommerce.Common.Application.Clock;

namespace SmartEcommerce.Common.Infrastructure.Clock;

internal sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
