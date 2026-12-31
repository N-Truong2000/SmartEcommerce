namespace SmartEcommerce.Modules.Auth.Infrastructure.Identity;

internal sealed class KeycloakAuthClient(HttpClient httpClient,
                                         IOptions<KeycloakOptions> options)
{
    private readonly KeycloakOptions _options = options.Value;

    public async Task<Result<AuthTokenModel>> LoginAsync(AuthLoginModel credentials,
                                                         CancellationToken cancellationToken = default)
    {
        var tokenUrl = _options.ResolveTokenUrl();
        if (tokenUrl.IsNullOrWhiteSpace())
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

        return await SendTokenRequestAsync(
            tokenUrl,
            parameters,
            AuthErrors.InvalidCredentials,
            "login",
            cancellationToken);
    }

    public async Task<Result<AuthTokenModel>> ExchangeAuthorizationCodeAsync(AuthCodeExchangeModel request,
                                                                           CancellationToken cancellationToken = default)
    {
        var tokenUrl = _options.ResolveTokenUrl();
        if (tokenUrl.IsNullOrWhiteSpace())
        {
            return AuthErrors.IdentityProviderFailure("Keycloak TokenUrl or Authority is not configured.");
        }

        var parameters = new List<KeyValuePair<string, string>>
        {
            new("grant_type", "authorization_code"),
            new("client_id", _options.ConfidentialClientId),
            new("client_secret", _options.ConfidentialClientSecret),
            new("code", request.Code),
            new("redirect_uri", request.RedirectUri)
        };

        if (request.CodeVerifier.IsNotNullOrWhiteSpace())
        {
            parameters.Add(new("code_verifier", request.CodeVerifier));
        }

        return await SendTokenRequestAsync(
            tokenUrl,
            parameters,
            AuthErrors.InvalidAuthorizationCode,
            "authorization code exchange",
            cancellationToken);
    }

    private async Task<Result<AuthTokenModel>> SendTokenRequestAsync(string tokenUrl,
                                                                     IEnumerable<KeyValuePair<string, string>> parameters,
                                                                     Error invalidGrantError,
                                                                     string operationName,
                                                                     CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, tokenUrl)
        {
            Content = new FormUrlEncodedContent(parameters)
        };

        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest)
        {
            var errorBody = await TryReadErrorAsync(response, cancellationToken);
            if (errorBody is not null && errorBody.Error.EqualsIgnoreCase("invalid_grant"))
            {
                return invalidGrantError;
            }

            if (errorBody is not null && errorBody.ErrorDescription.IsNotNullOrWhiteSpace())
            {
                return AuthErrors.IdentityProviderFailure(
                    $"Keycloak error ({errorBody.Error}): {errorBody.ErrorDescription}");
            }

            return invalidGrantError;
        }

        if (!response.IsSuccessStatusCode)
        {
            return AuthErrors.IdentityProviderFailure(
                $"Keycloak {operationName} failed with status code {(int)response.StatusCode}.");
        }

        var tokenResponse = await response.Content.ReadFromJsonAsync<KeycloakAuthTokenResponse>(cancellationToken);
        if (tokenResponse is null || tokenResponse.AccessToken.IsNullOrWhiteSpace())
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

    public async Task<Result> LogoutAsync(string refreshToken,
                                          CancellationToken cancellationToken = default)
    {
        var logoutUrl = _options.ResolveLogoutUrl();
        if (logoutUrl.IsNullOrWhiteSpace())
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

    private static async Task<KeycloakErrorResponse?> TryReadErrorAsync(HttpResponseMessage response,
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
