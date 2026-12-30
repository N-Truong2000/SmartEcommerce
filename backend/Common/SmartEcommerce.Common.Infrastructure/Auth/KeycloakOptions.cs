namespace SmartEcommerce.Common.Infrastructure.Auth;

public sealed class KeycloakOptions
{
    public const string SectionName = "Keycloak";

    public string Authority { get; set; } = string.Empty;
    public string Audience { get; set; } = "smartecommerce-api";
    public bool RequireHttpsMetadata { get; set; }
    public string AdminUrl { get; set; } = string.Empty;
    public string TokenUrl { get; set; } = string.Empty;
    public string LogoutUrl { get; set; } = string.Empty;
    public string ConfidentialClientId { get; set; } = string.Empty;
    public string ConfidentialClientSecret { get; set; } = string.Empty;

    public string ResolveTokenUrl()
    {
        if (!string.IsNullOrWhiteSpace(TokenUrl))
        {
            return TokenUrl;
        }

        return string.IsNullOrWhiteSpace(Authority)
            ? string.Empty
            : $"{Authority.TrimEnd('/')}/protocol/openid-connect/token";
    }

    public string ResolveLogoutUrl()
    {
        if (!string.IsNullOrWhiteSpace(LogoutUrl))
        {
            return LogoutUrl;
        }

        return string.IsNullOrWhiteSpace(Authority)
            ? string.Empty
            : $"{Authority.TrimEnd('/')}/protocol/openid-connect/logout";
    }

    public string ResolveAdminUsersUrl()
    {
        if (!string.IsNullOrWhiteSpace(AdminUrl))
        {
            return AdminUrl.TrimEnd('/');
        }

        if (string.IsNullOrWhiteSpace(Authority))
        {
            return string.Empty;
        }

        const string realmsSegment = "/realms/";
        var index = Authority.IndexOf(realmsSegment, StringComparison.OrdinalIgnoreCase);
        if (index < 0)
        {
            return string.Empty;
        }

        var baseUrl = Authority[..index].TrimEnd('/');
        var realm = Authority[(index + realmsSegment.Length)..].Trim('/');
        return $"{baseUrl}/admin/realms/{realm}/users";
    }
}
