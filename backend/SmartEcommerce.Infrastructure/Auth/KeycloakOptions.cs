namespace SmartEcommerce.Infrastructure.Auth;

public sealed class KeycloakOptions
{
    public const string SectionName = "Keycloak";

    public string Authority { get; set; } = string.Empty;
    public string Audience { get; set; } = "smartecommerce-api";
    public bool RequireHttpsMetadata { get; set; }
}
