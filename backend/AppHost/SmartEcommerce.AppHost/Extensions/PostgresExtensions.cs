namespace SmartEcommerce.AppHost.Extensions;

internal sealed record PostgresResources(IResourceBuilder<PostgresServerResource> Server,
                                         IResourceBuilder<PostgresDatabaseResource> AppDb,
                                         IResourceBuilder<PostgresDatabaseResource> HangfireDb,
                                         IResourceBuilder<PostgresDatabaseResource> KeycloakDb);

internal static class PostgresExtensions
{
    public static PostgresResources AddPostgresInfrastructure(this IDistributedApplicationBuilder builder)
    {
        var password = builder.AddParameter("postgres-password", secret: true);

        var postgres = builder.AddPostgres("postgres", password: password, port: 5432)
            .WithDataVolume("smartecommerce-postgres-data")
            .WithPgAdmin()
            .WithLifetime(ContainerLifetime.Persistent);

        var appDb = postgres.AddDatabase("smartecommercedb");
        var hangfireDb = postgres.AddDatabase("hangfiredb");
        var keycloakDb = postgres.AddDatabase("keycloakdb");

        return new PostgresResources(postgres, appDb, hangfireDb, keycloakDb);
    }
}
