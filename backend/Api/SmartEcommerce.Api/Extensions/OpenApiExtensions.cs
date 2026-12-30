namespace SmartEcommerce.Api.Extensions;

internal static class OpenApiExtensions
{
<<<<<<< HEAD
    public static IServiceCollection AddOpenApiAndScalar(
        this IServiceCollection services,
        IConfiguration configuration)
=======
    public static IServiceCollection AddOpenApiAndScalar(this IServiceCollection services,
                                                         IConfiguration configuration)
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        var apiVersions = configuration.GetConfiguredApiVersions();

        services
            .AddOptions<ScalarOptions>()
            .BindConfiguration("Scalar")
            .PostConfigure(options => options.AddDocuments(apiVersions))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        foreach (var version in apiVersions)
        {
            var documentName = version;
            services.AddOpenApi(documentName, options =>
            {
                options.AddDocumentTransformer<SecuritySchemesDocumentTransformer>();
                options.ShouldInclude = description =>
                    string.Equals(description.GroupName, documentName, StringComparison.OrdinalIgnoreCase);
            });
        }

        return services;
    }

    public static WebApplication UseOpenApiAndScalar(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return app;
        }

        app.MapOpenApi();
        app.MapScalarApiReference();

        return app;
    }
}
