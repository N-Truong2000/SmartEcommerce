namespace SmartEcommerce.Common.Presentation.Endpoints;

public static class EndpointStabilityExtensions
{
    public static TBuilder WithStability<TBuilder>(this TBuilder builder,
                                                   ApiStabilityLevel level,
                                                   string? reason = null)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.WithMetadata(new ApiStabilityMetadata(level, reason));
    }

    public static TBuilder Stable<TBuilder>(this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.WithStability(ApiStabilityLevel.Stable);
    }

    public static TBuilder Experimental<TBuilder>(this TBuilder builder,
                                                  string? reason = null)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.WithStability(ApiStabilityLevel.Experimental, reason);
    }

    public static TBuilder Deprecated<TBuilder>(this TBuilder builder,
                                                string? reason = null)
        where TBuilder : IEndpointConventionBuilder
    {
        return builder.WithStability(ApiStabilityLevel.Deprecated, reason);
    }
}
