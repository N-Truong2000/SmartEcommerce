namespace SmartEcommerce.AppHost.Extensions;

internal static class KeycloakExtensions
{
    public static IResourceBuilder<KeycloakResource> AddKeycloakInfrastructure(this IDistributedApplicationBuilder builder)
    {
        var username = builder.AddParameter("keycloak-username");
        var password = builder.AddParameter("keycloak-password", secret: true);

        return builder.AddKeycloak("keycloak", port: 8080, adminUsername: username, adminPassword: password)
            .WithDataVolume("smartecommerce-keycloak-data")
            .WithLifetime(ContainerLifetime.Persistent);
    }
}
