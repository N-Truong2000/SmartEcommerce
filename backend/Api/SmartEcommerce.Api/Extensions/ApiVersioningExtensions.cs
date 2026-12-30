namespace SmartEcommerce.Api.Extensions;

internal static class ApiVersioningExtensions
{
    public static string[] GetConfiguredApiVersions(this IConfiguration configuration) =>
        configuration.GetSection("ApiVersions").Get<string[]>() ?? ["v1", "v2"];

    public static IServiceCollection AddApiVersioningConfiguration(this IServiceCollection services)
    {
        services.ConfigureOptions<ConfigureApiVersioningOptions>();
        services.ConfigureOptions<ConfigureApiExplorerOptions>();
        services.AddApiVersioning().AddApiExplorer();

        return services;
    }

    public static WebApplication MapVersionedEndpoints(this WebApplication app)
    {
        var apiVersions = app.Configuration.GetConfiguredApiVersions();

        app.MapGet("/", () => Results.Ok(new
        {
            Service = "SmartEcommerce.Api",
            Docs = "/scalar/v1",
            OpenApi = "/openapi/v1.json",
            Versions = apiVersions,
            Hangfire = "/hangfire",
            Modules = new[] { "Auth", "Products", "Users" }
        }))
        .WithTags("Meta")
        .WithName("GetApiInfo");

        var apiVersionSet = app.NewApiVersionSet();
        foreach (var version in apiVersions)
        {
            if (ApiVersionParser.Default.TryParse(version.TrimStart('v', 'V'), out var apiVersion))
            {
                apiVersionSet.HasApiVersion(apiVersion);
            }
        }

        var versionedGroup = app.MapGroup("/api/v{version:apiVersion}")
            .WithApiVersionSet(apiVersionSet.ReportApiVersions().Build());

        app.MapEndpoints(versionedGroup);

        return app;
    }
}
