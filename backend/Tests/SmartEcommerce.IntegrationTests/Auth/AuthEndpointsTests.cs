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
        Assert.False(string.IsNullOrWhiteSpace(tokens.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(tokens.RefreshToken));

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
    public async Task OpenApiDocuments_ShouldBeAvailablePerVersion()
    {
        using var client = _factory.CreateClient();

        var v1Response = await client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, v1Response.StatusCode);
        var v1Body = await v1Response.Content.ReadAsStringAsync();
        Assert.Contains("/api/v1/auth/login", v1Body);

        var v2Response = await client.GetAsync("/openapi/v2.json");
        Assert.Equal(HttpStatusCode.OK, v2Response.StatusCode);
    }
}
