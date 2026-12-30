using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Modules.Auth.Application.Abstractions;
using SmartEcommerce.Modules.Auth.Domain;
using SmartEcommerce.Modules.Users.Contracts;

namespace SmartEcommerce.Modules.Auth.Application.Features.Authentication;

public sealed class AuthService(
    IAuthIdentityProvider authIdentityProvider,
    IUsersModuleApi usersModuleApi) : IAuthService
{
    public async Task<Result<AuthTokenResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await usersModuleApi.GetUserByEmailAsync(normalizedEmail, cancellationToken);

        if (user is { IsActive: false })
        {
            return AuthErrors.UserInactive;
        }

        var tokenResult = await authIdentityProvider.LoginAsync(
            new AuthLoginModel(normalizedEmail, request.Password),
            cancellationToken);

        if (tokenResult.IsFailure)
        {
            return tokenResult.Error;
        }

        var token = tokenResult.Value;
        return new AuthTokenResponse(
            token.AccessToken,
            token.RefreshToken,
            token.ExpiresIn,
            token.RefreshExpiresIn,
            token.TokenType);
    }

    public Task<Result> LogoutAsync(
        LogoutRequest request,
        CancellationToken cancellationToken = default) =>
        authIdentityProvider.LogoutAsync(request.RefreshToken.Trim(), cancellationToken);
}
