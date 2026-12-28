using Microsoft.Extensions.Logging;
using SmartEcommerce.Application.Abstractions.Jobs;

namespace SmartEcommerce.Infrastructure.Jobs;

public sealed class SampleBackgroundJob(ILogger<SampleBackgroundJob> logger) : ISampleBackgroundJob
{
    public Task ExecuteAsync(string message)
    {
        logger.LogInformation("Executing Hangfire background job at {Timestamp}: {Message}", DateTimeOffset.UtcNow, message);
        return Task.CompletedTask;
    }
}
