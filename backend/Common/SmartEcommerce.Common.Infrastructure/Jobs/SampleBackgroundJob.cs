using Microsoft.Extensions.Logging;
using SmartEcommerce.Common.Application.Jobs;

namespace SmartEcommerce.Common.Infrastructure.Jobs;

internal sealed class SampleBackgroundJob(ILogger<SampleBackgroundJob> logger) : ISampleBackgroundJob
{
    public Task ExecuteAsync(string message)
    {
        logger.LogInformation("Executing Hangfire background job at {Timestamp}: {Message}", DateTimeOffset.UtcNow, message);
        return Task.CompletedTask;
    }
}
