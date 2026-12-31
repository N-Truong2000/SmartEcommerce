namespace SmartEcommerce.Modules.Auth.Application.Abstractions;

public sealed record AuthLoginModel(string Email,
                                    string Password);

public sealed record AuthorizationUrlRequestModel(string RedirectUri,
                                                  string State,
                                                  string Scope,
                                                  string? CodeChallenge,
                                                  string? CodeChallengeMethod,
                                                  string? IdentityProviderHint);

public sealed record AuthCodeExchangeModel(string Code,
                                           string RedirectUri,
                                           string? CodeVerifier);

public sealed record AuthTokenModel(string AccessToken,
                                    string RefreshToken,
                                    int ExpiresIn,
                                    int RefreshExpiresIn,
                                    string TokenType);

public interface IAuthIdentityProvider
{
    Task<Result<AuthTokenModel>> LoginAsync(AuthLoginModel credentials,
                                            CancellationToken cancellationToken = default);

    Result<string> BuildAuthorizationUrl(AuthorizationUrlRequestModel request);

    Task<Result<AuthTokenModel>> ExchangeAuthorizationCodeAsync(AuthCodeExchangeModel request,
                                                                CancellationToken cancellationToken = default);

    Task<Result> LogoutAsync(string refreshToken,
                             CancellationToken cancellationToken = default);
}
