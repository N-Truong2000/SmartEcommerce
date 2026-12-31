namespace SmartEcommerce.Common.Presentation.Endpoints;

public enum ApiStabilityLevel
{
    Stable,
    Experimental,
    Deprecated
}

public sealed record ApiStabilityMetadata(ApiStabilityLevel Level,
                                          string? Reason = null);
