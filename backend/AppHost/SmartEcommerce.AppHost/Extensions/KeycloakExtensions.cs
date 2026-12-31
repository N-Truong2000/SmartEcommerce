namespace SmartEcommerce.AppHost.Extensions;

internal static class KeycloakExtensions
{
    public static IResourceBuilder<KeycloakResource> AddKeycloakInfrastructure(this IDistributedApplicationBuilder builder,
                                                                               IResourceBuilder<PostgresDatabaseResource> keycloakDb)
    {
        var username = builder.AddParameter("keycloak-username");
        var password = builder.AddParameter("keycloak-password", secret: true);

        return builder.AddKeycloak("keycloak", port: 8080, adminUsername: username, adminPassword: password)
            .WithEnvironment("KC_DB", "postgres")
            .WithEnvironment("KC_DB_URL", keycloakDb.Resource.JdbcConnectionString)
            .WithEnvironment("KC_DB_USERNAME", keycloakDb.Resource.Parent.UserNameReference)
            .WithEnvironment("KC_DB_PASSWORD", ReferenceExpression.Create($"{keycloakDb.Resource.Parent.PasswordParameter}"))
            .WithRealmImport("./Keycloak/realms")
            .WaitFor(keycloakDb)
            .WithLifetime(ContainerLifetime.Persistent);
    }
}
