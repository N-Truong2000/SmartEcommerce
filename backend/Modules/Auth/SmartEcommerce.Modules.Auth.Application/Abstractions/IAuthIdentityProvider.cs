namespace SmartEcommerce.Modules.Auth.Application.Abstractions;

public sealed record AuthLoginModel(string Email,
                                    string Password);

public sealed record AuthTokenModel(string AccessToken,
                                    string RefreshToken,
                                    int ExpiresIn,
                                    int RefreshExpiresIn,
                                    string TokenType);

public interface IAuthIdentityProvider
{
    Task<Result<AuthTokenModel>> LoginAsync(AuthLoginModel credentials,
                                            CancellationToken cancellationToken = default);

    Task<Result> LogoutAsync(string refreshToken,
                             CancellationToken cancellationToken = default);
}
