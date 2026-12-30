using NSubstitute;
using SmartEcommerce.Common.Domain.Results;
using SmartEcommerce.Modules.Auth.Application.Abstractions;
using SmartEcommerce.Modules.Auth.Application.Features.Authentication;
using SmartEcommerce.Modules.Auth.Domain;
using SmartEcommerce.Modules.Users.Contracts;
using Xunit;

namespace SmartEcommerce.UnitTests.Auth;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_ShouldReturnTokens_WhenCredentialsAreValid()
    {
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        identityProvider
            .LoginAsync(Arg.Any<AuthLoginModel>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new AuthTokenModel("access-1", "refresh-1", 300, 1800, "Bearer")));

        var usersApi = Substitute.For<IUsersModuleApi>();
        usersApi
            .GetUserByEmailAsync("buyer@example.com", Arg.Any<CancellationToken>())
            .Returns(new UserContract(Guid.NewGuid(), "kc-1", "buyer@example.com", "Minh", "Do", true));

        var service = new AuthService(identityProvider, usersApi);

        var result = await service.LoginAsync(new LoginRequest("  Buyer@Example.com ", "StrongPass123!"));

        Assert.True(result.IsSuccess);
        Assert.Equal("access-1", result.Value.AccessToken);
        Assert.Equal("refresh-1", result.Value.RefreshToken);
        Assert.Equal("Bearer", result.Value.TokenType);
        await identityProvider.Received(1).LoginAsync(
            Arg.Is<AuthLoginModel>(m => m.Email == "buyer@example.com" && m.Password == "StrongPass123!"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnForbidden_WhenUserIsInactive()
    {
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        var usersApi = Substitute.For<IUsersModuleApi>();
        usersApi
            .GetUserByEmailAsync("locked@example.com", Arg.Any<CancellationToken>())
            .Returns(new UserContract(Guid.NewGuid(), "kc-2", "locked@example.com", "Lan", "Le", false));

        var service = new AuthService(identityProvider, usersApi);

        var result = await service.LoginAsync(new LoginRequest("locked@example.com", "StrongPass123!"));

        Assert.True(result.IsFailure);
        Assert.Equal(AuthErrors.UserInactive.Code, result.Error.Code);
        await identityProvider.DidNotReceiveWithAnyArgs().LoginAsync(default!, default);
    }

    [Fact]
    public async Task LogoutAsync_ShouldDelegateRefreshTokenRevocationToIdentityProvider()
    {
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        identityProvider
            .LogoutAsync("refresh-1", Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var service = new AuthService(identityProvider, Substitute.For<IUsersModuleApi>());

        var result = await service.LogoutAsync(new LogoutRequest("  refresh-1  "));

        Assert.True(result.IsSuccess);
        await identityProvider.Received(1).LogoutAsync("refresh-1", Arg.Any<CancellationToken>());
    }
}
