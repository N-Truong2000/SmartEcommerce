namespace SmartEcommerce.AppHost.Extensions;

internal static class ApiServiceExtensions
{
    public static IResourceBuilder<DotnetProjectResource> AddApiService(this IDistributedApplicationBuilder builder,
                                                                        PostgresResources postgres,
                                                                        IResourceBuilder<RedisResource> redis,
                                                                        IResourceBuilder<KeycloakResource> keycloak)
    {
        return builder.AddDotnetProject("apiservice", "../../Api/SmartEcommerce.Api/SmartEcommerce.Api.csproj")
            .WithReference(postgres.AppDb)
            .WithReference(postgres.HangfireDb)
            .WithReference(redis)
            .WithReference(keycloak)
            .WaitFor(postgres.AppDb)
            .WaitFor(postgres.HangfireDb)
            .WaitFor(redis)
            .WaitFor(keycloak)
            .WithHttpHealthCheck("/health");
    }
}
