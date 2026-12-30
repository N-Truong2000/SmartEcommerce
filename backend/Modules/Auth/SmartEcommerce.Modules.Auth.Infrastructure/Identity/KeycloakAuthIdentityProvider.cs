using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Common.Infrastructure.Auth;
using SmartEcommerce.Modules.Auth.Application.Abstractions;
using SmartEcommerce.Modules.Auth.Domain;

namespace SmartEcommerce.Modules.Auth.Infrastructure.Identity;

internal sealed class KeycloakAuthIdentityProvider(
    KeycloakAuthClient keycloakAuthClient,
    IOptions<KeycloakOptions> options,
    ILogger<KeycloakAuthIdentityProvider> logger) : IAuthIdentityProvider
{
    private readonly KeycloakOptions _options = options.Value;

    public async Task<Result<AuthTokenModel>> LoginAsync(
        AuthLoginModel credentials,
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

    public async Task<Result> LogoutAsync(
        string refreshToken,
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
        !string.IsNullOrWhiteSpace(_options.ConfidentialClientId) &&
        !string.IsNullOrWhiteSpace(_options.ConfidentialClientSecret);
}
