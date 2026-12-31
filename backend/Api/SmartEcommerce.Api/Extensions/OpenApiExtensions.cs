namespace SmartEcommerce.Api.Extensions;

internal static class OpenApiExtensions
{
    public static IServiceCollection AddOpenApiAndScalar(this IServiceCollection services,
                                                         IConfiguration configuration)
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
                options.AddOperationTransformer<StabilityLevelOperationTransformer>();
                options.ShouldInclude = description =>
                    description.GroupName.EqualsIgnoreCase(documentName);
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
