using Hangfire;
using Microsoft.AspNetCore.Http.HttpResults;
using SmartEcommerce.Application.Abstractions.Jobs;

namespace SmartEcommerce.ApiService.Endpoints;

public static class JobEndpoints
{
    public static RouteGroupBuilder MapJobEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/jobs")
            .WithTags("Jobs");

        group.MapPost("/sample", EnqueueSampleJob)
            .WithName("EnqueueSampleJob")
            .WithSummary("Enqueue a sample Hangfire background job");

        return group;
    }

    private static Ok<object> EnqueueSampleJob(
        IBackgroundJobClient backgroundJobClient,
        string message = "Hello from Hangfire!")
    {
        var jobId = backgroundJobClient.Enqueue<ISampleBackgroundJob>(job => job.ExecuteAsync(message));
        return TypedResults.Ok<object>(new { JobId = jobId, Message = message });
    }
}
