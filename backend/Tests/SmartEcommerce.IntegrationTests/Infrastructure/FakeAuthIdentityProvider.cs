using System.Collections.Concurrent;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Modules.Auth.Application.Abstractions;
using SmartEcommerce.Modules.Auth.Domain;

namespace SmartEcommerce.IntegrationTests.Infrastructure;

public sealed class FakeAuthIdentityProvider : IAuthIdentityProvider
{
    private readonly ConcurrentDictionary<string, string> _activeRefreshTokens = new();

    public Task<Result<AuthTokenModel>> LoginAsync(
        AuthLoginModel credentials,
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

    public Task<Result> LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        _activeRefreshTokens.TryRemove(refreshToken, out _);
        return Task.FromResult(Result.Success());
    }
}
