namespace SmartEcommerce.UnitTests.Common;

public sealed class KeycloakOptionsTests
{
    [Fact]
    public void ResolveUrls_ShouldDeriveFromAuthority_WhenExplicitUrlsNotProvided()
    {
        var options = new KeycloakOptions
        {
            Authority = "http://localhost:8080/realms/smartecommerce"
        };

        Assert.Equal(
            "http://localhost:8080/realms/smartecommerce/protocol/openid-connect/auth",
            options.ResolveAuthorizationUrl());
        Assert.Equal(
            "http://localhost:8080/realms/smartecommerce/protocol/openid-connect/token",
            options.ResolveTokenUrl());
        Assert.Equal(
            "http://localhost:8080/realms/smartecommerce/protocol/openid-connect/logout",
            options.ResolveLogoutUrl());
        Assert.Equal(
            "http://localhost:8080/admin/realms/smartecommerce/users",
            options.ResolveAdminUsersUrl());
    }

    [Fact]
    public void ResolveUrls_ShouldPreferExplicitUrls_WhenConfigured()
    {
        var options = new KeycloakOptions
        {
            Authority = "http://localhost:8080/realms/smartecommerce",
            AuthorizationUrl = "http://keycloak:8080/realms/custom/protocol/openid-connect/auth",
            TokenUrl = "http://keycloak:8080/realms/custom/protocol/openid-connect/token",
            LogoutUrl = "http://keycloak:8080/realms/custom/protocol/openid-connect/logout",
            AdminUrl = "http://keycloak:8080/admin/realms/custom/users/"
        };

        Assert.Equal(
            "http://keycloak:8080/realms/custom/protocol/openid-connect/auth",
            options.ResolveAuthorizationUrl());
        Assert.Equal(
            "http://keycloak:8080/realms/custom/protocol/openid-connect/token",
            options.ResolveTokenUrl());
        Assert.Equal(
            "http://keycloak:8080/realms/custom/protocol/openid-connect/logout",
            options.ResolveLogoutUrl());
        Assert.Equal(
            "http://keycloak:8080/admin/realms/custom/users",
            options.ResolveAdminUsersUrl());
    }
}
