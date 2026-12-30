using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Common.Infrastructure.Auth;
using SmartEcommerce.Modules.Auth.Application.Abstractions;
using SmartEcommerce.Modules.Auth.Domain;

namespace SmartEcommerce.Modules.Auth.Infrastructure.Identity;

internal sealed class KeycloakAuthClient(
    HttpClient httpClient,
    IOptions<KeycloakOptions> options)
{
    private readonly KeycloakOptions _options = options.Value;

    public async Task<Result<AuthTokenModel>> LoginAsync(
        AuthLoginModel credentials,
        CancellationToken cancellationToken = default)
    {
        var tokenUrl = _options.ResolveTokenUrl();
        if (string.IsNullOrWhiteSpace(tokenUrl))
        {
            return AuthErrors.IdentityProviderFailure("Keycloak TokenUrl or Authority is not configured.");
        }

        var parameters = new KeyValuePair<string, string>[]
        {
            new("grant_type", "password"),
            new("client_id", _options.ConfidentialClientId),
            new("client_secret", _options.ConfidentialClientSecret),
            new("username", credentials.Email),
            new("password", credentials.Password),
            new("scope", "openid profile email")
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, tokenUrl)
        {
            Content = new FormUrlEncodedContent(parameters)
        };

        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest)
        {
            var errorBody = await TryReadErrorAsync(response, cancellationToken);
            if (string.Equals(errorBody?.Error, "invalid_grant", StringComparison.OrdinalIgnoreCase))
            {
                return AuthErrors.InvalidCredentials;
            }

            if (!string.IsNullOrWhiteSpace(errorBody?.ErrorDescription))
            {
                return AuthErrors.IdentityProviderFailure(
                    $"Keycloak error ({errorBody.Error}): {errorBody.ErrorDescription}");
            }

            return AuthErrors.InvalidCredentials;
        }

        if (!response.IsSuccessStatusCode)
        {
            return AuthErrors.IdentityProviderFailure(
                $"Keycloak login failed with status code {(int)response.StatusCode}.");
        }

        var tokenResponse = await response.Content.ReadFromJsonAsync<KeycloakAuthTokenResponse>(cancellationToken);
        if (tokenResponse is null || string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
        {
            return AuthErrors.IdentityProviderFailure("Failed to deserialize access token from Keycloak.");
        }

        return new AuthTokenModel(
            tokenResponse.AccessToken,
            tokenResponse.RefreshToken,
            tokenResponse.ExpiresIn,
            tokenResponse.RefreshExpiresIn,
            tokenResponse.TokenType);
    }

    public async Task<Result> LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var logoutUrl = _options.ResolveLogoutUrl();
        if (string.IsNullOrWhiteSpace(logoutUrl))
        {
            return Result.Failure(AuthErrors.IdentityProviderFailure("Keycloak LogoutUrl or Authority is not configured."));
        }

        var parameters = new KeyValuePair<string, string>[]
        {
            new("client_id", _options.ConfidentialClientId),
            new("client_secret", _options.ConfidentialClientSecret),
            new("refresh_token", refreshToken)
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, logoutUrl)
        {
            Content = new FormUrlEncodedContent(parameters)
        };

        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return Result.Failure(AuthErrors.IdentityProviderFailure(
                $"Keycloak logout failed with status code {(int)response.StatusCode}."));
        }

        return Result.Success();
    }

    private static async Task<KeycloakErrorResponse?> TryReadErrorAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<KeycloakErrorResponse>(cancellationToken);
        }
        catch
        {
            return null;
        }
    }
}
