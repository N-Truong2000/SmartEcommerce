using Hangfire;
using Microsoft.AspNetCore.Http.HttpResults;
using SmartEcommerce.Common.Application.Jobs;
using SmartEcommerce.Common.Presentation.Endpoints;

namespace SmartEcommerce.Api.Endpoints;

internal sealed class JobEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/jobs")
            .WithTags("Jobs");

        group.MapPost("/sample", EnqueueSampleJob)
            .WithName("EnqueueSampleJob")
            .WithSummary("Enqueue a sample Hangfire background job");
    }

    private static Ok<object> EnqueueSampleJob(
        IBackgroundJobClient backgroundJobClient,
        string message = "Hello from Hangfire!")
    {
        var jobId = backgroundJobClient.Enqueue<ISampleBackgroundJob>(job => job.ExecuteAsync(message));
        return TypedResults.Ok<object>(new { JobId = jobId, Message = message });
    }
}
