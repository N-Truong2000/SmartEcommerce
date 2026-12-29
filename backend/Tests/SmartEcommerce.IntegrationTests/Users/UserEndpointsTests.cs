using System.Net;
using System.Net.Http.Json;
using SmartEcommerce.IntegrationTests.Infrastructure;
using SmartEcommerce.Modules.Users.Application.Features.Users;
using Xunit;

namespace SmartEcommerce.IntegrationTests.Users;

public sealed class UserEndpointsTests : IClassFixture<SmartEcommerceWebApplicationFactory>
{
    private readonly SmartEcommerceWebApplicationFactory _factory;

    public UserEndpointsTests(SmartEcommerceWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task RegisterUser_ShouldCreateUserInKeycloakAndLocalStore()
    {
        using var client = _factory.CreateClient();
        var request = new RegisterUserRequest("newuser@example.com", "StrongPass123!", "Anh", "Pham");

        var response = await client.PostAsJsonAsync("/api/users/register", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<UserResponse>();
        Assert.NotNull(created);
        Assert.StartsWith("kc-", created.IdentityId);
        Assert.Equal("newuser@example.com", created.Email);
    }

    [Fact]
    public async Task GetCurrentUser_ShouldReturnUnauthorized_WhenNoTokenProvided()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/users/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAndUpdateCurrentUser_ShouldSyncKeycloakClaimsAndTransformRealmRoles()
    {
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.IdentityIdHeader, "kc-sub-42");
        client.DefaultRequestHeaders.Add(TestAuthHandler.EmailHeader, "keycloak.user@example.com");
        client.DefaultRequestHeaders.Add(TestAuthHandler.FirstNameHeader, "Khoa");
        client.DefaultRequestHeaders.Add(TestAuthHandler.LastNameHeader, "Tran");
        client.DefaultRequestHeaders.Add(TestAuthHandler.RolesHeader, "customer,admin");

        var meResponse = await client.GetAsync("/api/users/me");

        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);
        var profile = await meResponse.Content.ReadFromJsonAsync<UserResponse>();
        Assert.NotNull(profile);
        Assert.Equal("kc-sub-42", profile.IdentityId);
        Assert.Equal("keycloak.user@example.com", profile.Email);
        Assert.Contains("customer", profile.Roles);
        Assert.Contains("admin", profile.Roles);

        var updateResponse = await client.PutAsJsonAsync(
            "/api/users/me",
            new UpdateUserProfileRequest("Khoa Updated", "Tran Updated"));

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<UserResponse>();
        Assert.NotNull(updated);
        Assert.Equal("Khoa Updated", updated.FirstName);
        Assert.Equal("Tran Updated", updated.LastName);
    }
}
