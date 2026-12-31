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

    [Fact]
    public async Task GetAuthorizationUrlQueryHandler_ShouldBuildUrlAndGenerateState_WhenStateNotProvided()
    {
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        identityProvider
            .BuildAuthorizationUrl(Arg.Any<AuthorizationUrlRequestModel>())
            .Returns(call =>
            {
                var req = call.Arg<AuthorizationUrlRequestModel>();
                return Result.Success($"https://keycloak.local/auth?state={req.State}&method={req.CodeChallengeMethod}");
            });

        var handler = new GetAuthorizationUrlQueryHandler(identityProvider);

        var result = await handler.Handle(
            new GetAuthorizationUrlQuery(
                "http://localhost:4200/auth/callback",
                CodeChallenge: "challenge-123",
                IdentityProviderHint: " google "),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.State.IsNotNullOrWhiteSpace());
        Assert.Contains("method=S256", result.Value.AuthorizationUrl);
        identityProvider.Received(1).BuildAuthorizationUrl(
            Arg.Is<AuthorizationUrlRequestModel>(m =>
                m.RedirectUri == "http://localhost:4200/auth/callback" &&
                m.Scope == "openid profile email" &&
                m.CodeChallenge == "challenge-123" &&
                m.CodeChallengeMethod == "S256" &&
                m.IdentityProviderHint == "google" &&
                m.State == result.Value.State));
    }

    [Fact]
    public async Task GetAuthorizationUrlQueryHandler_ShouldReturnValidationError_WhenRedirectUriIsInvalid()
    {
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        var handler = new GetAuthorizationUrlQueryHandler(identityProvider);

        var result = await handler.Handle(
            new GetAuthorizationUrlQuery("javascript:alert(1)"),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(AuthErrors.InvalidRedirectUri.Code, result.Error.Code);
        identityProvider.DidNotReceiveWithAnyArgs().BuildAuthorizationUrl(default!);
    }

    [Fact]
    public async Task GetAuthorizationUrlQueryHandler_ShouldReturnValidationError_WhenCodeChallengeMethodIsInvalid()
    {
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        var handler = new GetAuthorizationUrlQueryHandler(identityProvider);

        var result = await handler.Handle(
            new GetAuthorizationUrlQuery(
                "http://localhost:4200/auth/callback",
                CodeChallenge: "challenge-123",
                CodeChallengeMethod: "MD5"),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(AuthErrors.InvalidCodeChallengeMethod.Code, result.Error.Code);
        identityProvider.DidNotReceiveWithAnyArgs().BuildAuthorizationUrl(default!);
    }

    [Fact]
    public async Task ExchangeAuthorizationCodeCommandHandler_ShouldReturnTokens_WhenCodeIsValid()
    {
        var jwt = CreateJwtWithEmail("Buyer@Example.com");
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        identityProvider
            .ExchangeAuthorizationCodeAsync(Arg.Any<AuthCodeExchangeModel>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new AuthTokenModel(jwt, "refresh-v2", 300, 1800, "Bearer")));

        var usersApi = Substitute.For<IUsersModuleApi>();
        usersApi
            .GetUserByEmailAsync("buyer@example.com", Arg.Any<CancellationToken>())
            .Returns(new UserContract(Guid.NewGuid(), "kc-1", "buyer@example.com", "Minh", "Do", true));

        var handler = new ExchangeAuthorizationCodeCommandHandler(identityProvider, usersApi);

        var result = await handler.Handle(
            new ExchangeAuthorizationCodeCommand(
                " auth-code-1 ",
                " http://localhost:4200/auth/callback ",
                " " + new string('v', 43) + " "),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(jwt, result.Value.AccessToken);
        Assert.Equal("refresh-v2", result.Value.RefreshToken);
        await identityProvider.Received(1).ExchangeAuthorizationCodeAsync(
            Arg.Is<AuthCodeExchangeModel>(m =>
                m.Code == "auth-code-1" &&
                m.RedirectUri == "http://localhost:4200/auth/callback" &&
                m.CodeVerifier == new string('v', 43)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExchangeAuthorizationCodeCommandHandler_ShouldReturnForbiddenAndRevokeToken_WhenJwtEmailBelongsToInactiveUser()
    {
        var jwt = CreateJwtWithEmail("locked@example.com");
        var identityProvider = Substitute.For<IAuthIdentityProvider>();
        identityProvider
            .ExchangeAuthorizationCodeAsync(Arg.Any<AuthCodeExchangeModel>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new AuthTokenModel(jwt, "refresh-to-revoke", 300, 1800, "Bearer")));
        identityProvider
            .LogoutAsync("refresh-to-revoke", Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var usersApi = Substitute.For<IUsersModuleApi>();
        usersApi
            .GetUserByEmailAsync("locked@example.com", Arg.Any<CancellationToken>())
            .Returns(new UserContract(Guid.NewGuid(), "kc-2", "locked@example.com", "Lan", "Le", false));

        var handler = new ExchangeAuthorizationCodeCommandHandler(identityProvider, usersApi);

        var result = await handler.Handle(
            new ExchangeAuthorizationCodeCommand("auth-code-2", "http://localhost:4200/auth/callback"),
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(AuthErrors.UserInactive.Code, result.Error.Code);
        await identityProvider.Received(1).LogoutAsync("refresh-to-revoke", Arg.Any<CancellationToken>());
    }

    private static string CreateJwtWithEmail(string email)
    {
        var header = Base64UrlEncode("""{"alg":"none","typ":"JWT"}""");
        var payload = Base64UrlEncode($$"""{"email":"{{email}}"}""");
        return $"{header}.{payload}.sig";
    }

    private static string Base64UrlEncode(string value) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(value))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
}
