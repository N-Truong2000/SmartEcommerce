namespace SmartEcommerce.IntegrationTests.Infrastructure;

public sealed class FakeAuthIdentityProvider : IAuthIdentityProvider
{
    private readonly ConcurrentDictionary<string, string> _activeRefreshTokens = new();

    public Task<Result<AuthTokenModel>> LoginAsync(AuthLoginModel credentials,
                                                   CancellationToken cancellationToken = default)
    {
        if (credentials.Email != "valid@example.com" || credentials.Password != "StrongPass123!")
        {
            return Task.FromResult(Result.Failure<AuthTokenModel>(AuthErrors.InvalidCredentials));
        }

        var accessToken = $"fake-access-{Guid.NewGuid():N}";
        var refreshToken = $"fake-refresh-{Guid.NewGuid():N}";
        _activeRefreshTokens[refreshToken] = credentials.Email;

        return Task.FromResult(Result.Success(new AuthTokenModel(
            accessToken,
            refreshToken,
            ExpiresIn: 300,
            RefreshExpiresIn: 1800,
            TokenType: "Bearer")));
    }

    public Result<string> BuildAuthorizationUrl(AuthorizationUrlRequestModel request)
    {
        var queryParameters = new List<string>
        {
            "client_id=fake-client",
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

        return Result.Success(
            $"https://fake-keycloak.local/realms/smartecommerce/protocol/openid-connect/auth?{string.Join("&", queryParameters)}");
    }

    public Task<Result<AuthTokenModel>> ExchangeAuthorizationCodeAsync(AuthCodeExchangeModel request,
                                                                       CancellationToken cancellationToken = default)
    {
        if (request.Code != "valid-auth-code" || request.RedirectUri != "http://localhost:4200/auth/callback")
        {
            return Task.FromResult(Result.Failure<AuthTokenModel>(AuthErrors.InvalidAuthorizationCode));
        }

        var accessToken = $"fake-access-{Guid.NewGuid():N}";
        var refreshToken = $"fake-refresh-{Guid.NewGuid():N}";
        _activeRefreshTokens[refreshToken] = "oauth-user@example.com";

        return Task.FromResult(Result.Success(new AuthTokenModel(
            accessToken,
            refreshToken,
            ExpiresIn: 300,
            RefreshExpiresIn: 1800,
            TokenType: "Bearer")));
    }

    public Task<Result> LogoutAsync(string refreshToken,
                                    CancellationToken cancellationToken = default)
    {
        _activeRefreshTokens.TryRemove(refreshToken, out _);
        return Task.FromResult(Result.Success());
    }
}
