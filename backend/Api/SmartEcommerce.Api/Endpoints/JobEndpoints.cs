namespace SmartEcommerce.Api.Endpoints;

internal sealed class JobEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/jobs")
            .WithTags("Jobs")
            .MapToApiVersion(2.0);

        group.MapPost("/sample", EnqueueSampleJob)
            .WithName("EnqueueSampleJob")
            .WithSummary("Enqueue a sample Hangfire background job");
    }

    private static Ok<object> EnqueueSampleJob(IBackgroundJobClient backgroundJobClient,
                                               string message = "Hello from Hangfire!")
    {
        var jobId = backgroundJobClient.Enqueue<ISampleBackgroundJob>(job => job.ExecuteAsync(message));
        return TypedResults.Ok<object>(new { JobId = jobId, Message = message });
    }
}
