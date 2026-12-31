namespace SmartEcommerce.Common.Infrastructure.Auth;

public sealed class KeycloakOptions
{
    public const string SectionName = "Keycloak";

    public string Authority { get; set; } = string.Empty;
    public string Audience { get; set; } = "smartecommerce-api";
    public bool RequireHttpsMetadata { get; set; }
    public string AdminUrl { get; set; } = string.Empty;
    public string AuthorizationUrl { get; set; } = string.Empty;
    public string TokenUrl { get; set; } = string.Empty;
    public string LogoutUrl { get; set; } = string.Empty;
    public string ConfidentialClientId { get; set; } = string.Empty;
    public string ConfidentialClientSecret { get; set; } = string.Empty;

    public string ResolveAuthorizationUrl()
    {
        if (AuthorizationUrl.IsNotNullOrWhiteSpace())
        {
            return AuthorizationUrl;
        }

        return Authority.IsNullOrWhiteSpace()
            ? string.Empty
            : $"{Authority.TrimEnd('/')}/protocol/openid-connect/auth";
    }

    public string ResolveTokenUrl()
    {
        if (TokenUrl.IsNotNullOrWhiteSpace())
        {
            return TokenUrl;
        }

        return Authority.IsNullOrWhiteSpace()
            ? string.Empty
            : $"{Authority.TrimEnd('/')}/protocol/openid-connect/token";
    }

    public string ResolveLogoutUrl()
    {
        if (LogoutUrl.IsNotNullOrWhiteSpace())
        {
            return LogoutUrl;
        }

        return Authority.IsNullOrWhiteSpace()
            ? string.Empty
            : $"{Authority.TrimEnd('/')}/protocol/openid-connect/logout";
    }

    public string ResolveAdminUsersUrl()
    {
        if (AdminUrl.IsNotNullOrWhiteSpace())
        {
            return AdminUrl.TrimEnd('/');
        }

        if (Authority.IsNullOrWhiteSpace())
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
