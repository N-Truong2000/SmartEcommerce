namespace SmartEcommerce.IntegrationTests.Auth;

public sealed class AuthEndpointsTests : IClassFixture<SmartEcommerceWebApplicationFactory>
{
    private readonly SmartEcommerceWebApplicationFactory _factory;

    public AuthEndpointsTests(SmartEcommerceWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task LoginAndLogout_ShouldSucceed_WhenCredentialsAreValid()
    {
        using var client = _factory.CreateClient();

        var loginResponse = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("valid@example.com", "StrongPass123!"));
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var tokens = await loginResponse.Content.ReadFromJsonAsync<AuthTokenResponse>();
        Assert.NotNull(tokens);
        Assert.True(tokens.AccessToken.IsNotNullOrWhiteSpace());
        Assert.True(tokens.RefreshToken.IsNotNullOrWhiteSpace());

        var logoutResponse = await client.PostAsJsonAsync(
            "/api/v1/auth/logout",
            new LogoutRequest(tokens.RefreshToken));
        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);
    }

    [Fact]
    public async Task Login_ShouldReturnUnauthorized_WhenCredentialsAreInvalid()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("unknown@example.com", "WrongPassword!"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_ShouldReturnBadRequest_WhenRefreshTokenIsEmpty()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/logout",
            new LogoutRequest(""));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task LoginV2_GetAuthorizationUrl_ShouldReturnUrlAndState_WhenRedirectUriIsValid()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync(
            "/api/v2/auth/login?redirectUri=http%3A%2F%2Flocalhost%3A4200%2Fauth%2Fcallback&codeChallenge=test-challenge-value&idpHint=google");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<AuthorizationUrlResponse>();
        Assert.NotNull(body);
        Assert.True(body.State.IsNotNullOrWhiteSpace());
        Assert.Contains("response_type=code", body.AuthorizationUrl);
        Assert.Contains("code_challenge=test-challenge-value", body.AuthorizationUrl);
        Assert.Contains("code_challenge_method=S256", body.AuthorizationUrl);
        Assert.Contains("kc_idp_hint=google", body.AuthorizationUrl);
    }

    [Fact]
    public async Task LoginV2_GetAuthorizationUrl_ShouldReturnBadRequest_WhenRedirectUriIsInvalid()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v2/auth/login?redirectUri=not-a-valid-uri");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task LoginV2_GetAuthorizationUrl_ShouldSucceed_WithRealKeycloakAuthIdentityProvider()
    {
        using var factory = _factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices((context, services) =>
            {
                services.RemoveAll<IAuthIdentityProvider>();
                services.AddAuthModule(context.Configuration);
            }));
        using var client = factory.CreateClient();

        var response = await client.GetAsync(
            "/api/v2/auth/login?redirectUri=https%3A%2F%2Flocalhost%3A5001%2Fscalar%2Fv2");
        var rawBody = await response.Content.ReadAsStringAsync();

        Assert.True(response.StatusCode == HttpStatusCode.OK, $"Expected 200 OK but got {(int)response.StatusCode}: {rawBody}");

        var body = JsonSerializer.Deserialize<AuthorizationUrlResponse>(
            rawBody,
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.NotNull(body);
        Assert.StartsWith("https://localhost:8080/realms/smartecommerce/protocol/openid-connect/auth?", body.AuthorizationUrl);
        Assert.Contains("client_id=smartecommerce-confidential-client", body.AuthorizationUrl);
        Assert.Contains("response_type=code", body.AuthorizationUrl);
    }

    [Fact]
    public async Task LoginV2_ExchangeCodeAndLogout_ShouldSucceed_WhenCodeIsValid()
    {
        using var client = _factory.CreateClient();

        var loginResponse = await client.PostAsJsonAsync(
            "/api/v2/auth/login",
            new AuthorizationCodeLoginRequest(
                "valid-auth-code",
                "http://localhost:4200/auth/callback",
                new string('a', 43)));
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var tokens = await loginResponse.Content.ReadFromJsonAsync<AuthTokenResponse>();
        Assert.NotNull(tokens);
        Assert.True(tokens.AccessToken.IsNotNullOrWhiteSpace());
        Assert.True(tokens.RefreshToken.IsNotNullOrWhiteSpace());

        var logoutResponse = await client.PostAsJsonAsync(
            "/api/v2/auth/logout",
            new LogoutRequest(tokens.RefreshToken));
        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);
    }

    [Fact]
    public async Task LoginV2_ExchangeCode_ShouldReturnUnauthorized_WhenCodeIsInvalid()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v2/auth/login",
            new AuthorizationCodeLoginRequest(
                "expired-code",
                "http://localhost:4200/auth/callback"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task LoginV2_ExchangeCode_ShouldReturnBadRequest_WhenCodeVerifierIsTooShort()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v2/auth/login",
            new AuthorizationCodeLoginRequest(
                "valid-auth-code",
                "http://localhost:4200/auth/callback",
                "short"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task OpenApiDocuments_ShouldBeAvailablePerVersion()
    {
        using var client = _factory.CreateClient();

        var v1Response = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, v1Response.StatusCode);
        using (var v1Doc = JsonDocument.Parse(await v1Response.Content.ReadAsStringAsync()))
        {
            var v1LoginPost = v1Doc.RootElement
                .GetProperty("paths")
                .GetProperty("/api/v1/auth/login")
                .GetProperty("post");
            Assert.True(v1LoginPost.GetProperty("deprecated").GetBoolean());
            Assert.Equal("deprecated", v1LoginPost.GetProperty("x-scalar-stability").GetString());
        }

        var v2Response = await client.GetAsync("/openapi/v2.json");
        Assert.Equal(HttpStatusCode.OK, v2Response.StatusCode);
        using (var v2Doc = JsonDocument.Parse(await v2Response.Content.ReadAsStringAsync()))
        {
            var v2Login = v2Doc.RootElement
                .GetProperty("paths")
                .GetProperty("/api/v2/auth/login");
            Assert.Equal("stable", v2Login.GetProperty("get").GetProperty("x-scalar-stability").GetString());
            Assert.Equal("stable", v2Login.GetProperty("post").GetProperty("x-scalar-stability").GetString());
        }
    }
}
