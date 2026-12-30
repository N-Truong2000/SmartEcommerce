namespace SmartEcommerce.AppHost.Extensions;

internal sealed record SqlServerResources(IResourceBuilder<SqlServerServerResource> Server,
                                          IResourceBuilder<SqlServerDatabaseResource> UmbracoDb);

internal static class SqlServerExtensions
{
    public static SqlServerResources AddSqlServerInfrastructure(this IDistributedApplicationBuilder builder)
    {
        var password = builder.AddParameter("sqlserver-password", secret: true);

        var sqlServer = builder.AddSqlServer("sqlserver", password: password, port: 14330)
            .WithDataVolume("smartecommerce-sqlserver-data")
            .WithLifetime(ContainerLifetime.Persistent);

        var umbracoDb = sqlServer.AddDatabase("umbracodb");

        return new SqlServerResources(sqlServer, umbracoDb);
    }
}
