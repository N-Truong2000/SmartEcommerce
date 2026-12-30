namespace SmartEcommerce.UnitTests.Auth;

public sealed class AuthHandlerTests
{
    [Fact]
    public async Task LoginCommandHandler_ShouldReturnTokens_WhenCredentialsAreValid()
    {
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        identityProvider
            .LoginAsync(Arg.Any<AuthLoginModel>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new AuthTokenModel("access-1", "refresh-1", 300, 1800, "Bearer")));

        var usersApi = Substitute.For<IUsersModuleApi>();
        usersApi
            .GetUserByEmailAsync("buyer@example.com", Arg.Any<CancellationToken>())
            .Returns(new UserContract(Guid.NewGuid(), "kc-1", "buyer@example.com", "Minh", "Do", true));

        var handler = new LoginCommandHandler(identityProvider, usersApi);

        var result = await handler.Handle(new LoginCommand("  Buyer@Example.com ", "StrongPass123!"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("access-1", result.Value.AccessToken);
        Assert.Equal("refresh-1", result.Value.RefreshToken);
        Assert.Equal("Bearer", result.Value.TokenType);
        await identityProvider.Received(1).LoginAsync(
            Arg.Is<AuthLoginModel>(m => m.Email == "buyer@example.com" && m.Password == "StrongPass123!"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoginCommandHandler_ShouldReturnForbidden_WhenUserIsInactive()
    {
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        var usersApi = Substitute.For<IUsersModuleApi>();
        usersApi
            .GetUserByEmailAsync("locked@example.com", Arg.Any<CancellationToken>())
            .Returns(new UserContract(Guid.NewGuid(), "kc-2", "locked@example.com", "Lan", "Le", false));

        var handler = new LoginCommandHandler(identityProvider, usersApi);

        var result = await handler.Handle(new LoginCommand("locked@example.com", "StrongPass123!"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(AuthErrors.UserInactive.Code, result.Error.Code);
        await identityProvider.DidNotReceiveWithAnyArgs().LoginAsync(default!, default);
    }

    [Fact]
    public async Task LogoutCommandHandler_ShouldDelegateRefreshTokenRevocationToIdentityProvider()
    {
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        identityProvider
            .LogoutAsync("refresh-1", Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var handler = new LogoutCommandHandler(identityProvider);

        var result = await handler.Handle(new LogoutCommand("  refresh-1  "), CancellationToken.None);

        Assert.True(result.IsSuccess);
        await identityProvider.Received(1).LogoutAsync("refresh-1", Arg.Any<CancellationToken>());
    }
}
