namespace SmartEcommerce.AppHost.Extensions;

internal static class WebFrontendExtensions
{
    public static IDistributedApplicationBuilder AddWebFrontend(this IDistributedApplicationBuilder builder,
                                                                IResourceBuilder<DotnetProjectResource> apiService,
                                                                IResourceBuilder<DotnetProjectResource> cms)
    {
        builder.AddJavaScriptApp("webfrontend", "../../../frontend/SmartEcommerce.Web", "start")
            .WithNpm(install: true)
            .WithReference(apiService)
            .WithReference(cms)
            .WaitFor(apiService)
            .WithHttpEndpoint(port: 4200, targetPort: 4200, isProxied: false)
            .WithExternalHttpEndpoints();

        return builder;
    }
}
