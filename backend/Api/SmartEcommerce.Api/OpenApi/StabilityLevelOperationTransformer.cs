namespace SmartEcommerce.Api.OpenApi;

internal sealed class StabilityLevelOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation,
                               OpenApiOperationTransformerContext context,
                               CancellationToken cancellationToken)
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata
            .OfType<ApiStabilityMetadata>()
            .LastOrDefault();

        if (metadata is null)
        {
            return Task.CompletedTask;
        }

        var stabilityValue = metadata.Level switch
        {
            ApiStabilityLevel.Stable => "stable",
            ApiStabilityLevel.Experimental => "experimental",
            ApiStabilityLevel.Deprecated => "deprecated",
            _ => "stable"
        };

        operation.Extensions ??= new Dictionary<string, IOpenApiExtension>();
        operation.Extensions["x-scalar-stability"] = new JsonNodeExtension(JsonValue.Create(stabilityValue));

        if (metadata.Level == ApiStabilityLevel.Deprecated)
        {
            operation.Deprecated = true;
        }

        if (metadata.Reason.IsNotNullOrWhiteSpace())
        {
            if (operation.Description.IsNullOrWhiteSpace())
            {
                operation.Description = metadata.Reason;
            }
            else if (!operation.Description.Contains(metadata.Reason, StringComparison.Ordinal))
            {
                operation.Description = $"{operation.Description}\n\n{metadata.Reason}";
            }
        }

        return Task.CompletedTask;
    }
}
