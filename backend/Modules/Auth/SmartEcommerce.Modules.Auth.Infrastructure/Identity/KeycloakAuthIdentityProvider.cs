namespace SmartEcommerce.Modules.Auth.Infrastructure.Identity;

internal sealed class KeycloakAuthIdentityProvider(KeycloakAuthClient keycloakAuthClient,
                                                   IOptions<KeycloakOptions> options,
                                                   ILogger<KeycloakAuthIdentityProvider> logger) : IAuthIdentityProvider
{
    private readonly KeycloakOptions _options = options.Value;

    public async Task<Result<AuthTokenModel>> LoginAsync(AuthLoginModel credentials,
                                                         CancellationToken cancellationToken = default)
    {
        if (!HasClientCredentials())
        {
            return AuthErrors.IdentityProviderFailure(
                "Keycloak client credentials (Keycloak:ConfidentialClientId and Keycloak:ConfidentialClientSecret) are not configured.");
        }

        try
        {
            return await keycloakAuthClient.LoginAsync(credentials, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Keycloak login request failed for {Email}", credentials.Email);
            return AuthErrors.IdentityProviderFailure("Unable to reach Keycloak identity provider.");
        }
        catch (InvalidOperationException ex)
        {
            logger.LogError(ex, "Keycloak configuration error during login for {Email}", credentials.Email);
            return AuthErrors.IdentityProviderFailure(ex.Message);
        }
    }

    public Result<string> BuildAuthorizationUrl(AuthorizationUrlRequestModel request)
    {
        if (_options.ConfidentialClientId.IsNullOrWhiteSpace())
        {
            return AuthErrors.IdentityProviderFailure(
                "Keycloak client ID (Keycloak:ConfidentialClientId) is not configured.");
        }

        var authorizationUrl = _options.ResolveAuthorizationUrl();
        if (authorizationUrl.IsNullOrWhiteSpace())
        {
            return AuthErrors.IdentityProviderFailure("Keycloak AuthorizationUrl or Authority is not configured.");
        }

        var queryParameters = new List<string>
        {
            $"client_id={Uri.EscapeDataString(_options.ConfidentialClientId)}",
            "response_type=code",
            $"redirect_uri={Uri.EscapeDataString(request.RedirectUri)}",
            $"scope={Uri.EscapeDataString(request.Scope)}",
            $"state={Uri.EscapeDataString(request.State)}"
        };

        if (request.CodeChallenge.IsNotNullOrWhiteSpace())
        {
            queryParameters.Add($"code_challenge={Uri.EscapeDataString(request.CodeChallenge)}");
            if (request.CodeChallengeMethod.IsNotNullOrWhiteSpace())
            {
                queryParameters.Add($"code_challenge_method={Uri.EscapeDataString(request.CodeChallengeMethod)}");
            }
        }

        if (request.IdentityProviderHint.IsNotNullOrWhiteSpace())
        {
            queryParameters.Add($"kc_idp_hint={Uri.EscapeDataString(request.IdentityProviderHint)}");
        }

        var separator = authorizationUrl.Contains('?', StringComparison.Ordinal) ? "&" : "?";
        return Result.Success($"{authorizationUrl}{separator}{string.Join("&", queryParameters)}");
    }

    public async Task<Result<AuthTokenModel>> ExchangeAuthorizationCodeAsync(AuthCodeExchangeModel request,
                                                                           CancellationToken cancellationToken = default)
    {
        if (!HasClientCredentials())
        {
            return AuthErrors.IdentityProviderFailure(
                "Keycloak client credentials (Keycloak:ConfidentialClientId and Keycloak:ConfidentialClientSecret) are not configured.");
        }

        try
        {
            return await keycloakAuthClient.ExchangeAuthorizationCodeAsync(request, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Keycloak authorization code exchange failed");
            return AuthErrors.IdentityProviderFailure("Unable to reach Keycloak identity provider.");
        }
        catch (InvalidOperationException ex)
        {
            logger.LogError(ex, "Keycloak configuration error during authorization code exchange");
            return AuthErrors.IdentityProviderFailure(ex.Message);
        }
    }

    public async Task<Result> LogoutAsync(string refreshToken,
                                          CancellationToken cancellationToken = default)
    {
        if (!HasClientCredentials())
        {
            return Result.Failure(AuthErrors.IdentityProviderFailure(
                "Keycloak client credentials (Keycloak:ConfidentialClientId and Keycloak:ConfidentialClientSecret) are not configured."));
        }

        try
        {
            return await keycloakAuthClient.LogoutAsync(refreshToken, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Keycloak logout request failed");
            return Result.Failure(AuthErrors.IdentityProviderFailure("Unable to reach Keycloak identity provider."));
        }
        catch (InvalidOperationException ex)
        {
            logger.LogError(ex, "Keycloak configuration error during logout");
            return Result.Failure(AuthErrors.IdentityProviderFailure(ex.Message));
        }
    }

    private bool HasClientCredentials() =>
        _options.ConfidentialClientId.IsNotNullOrWhiteSpace() &&
        _options.ConfidentialClientSecret.IsNotNullOrWhiteSpace();
}
