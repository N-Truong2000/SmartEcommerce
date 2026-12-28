var builder = DistributedApplication.CreateBuilder(args);

// Infrastructure containers
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume("smartecommerce-postgres-data")
    .WithPgAdmin()
    .WithLifetime(ContainerLifetime.Persistent);

var appDb = postgres.AddDatabase("smartecommercedb");
var hangfireDb = postgres.AddDatabase("hangfiredb");

var redis = builder.AddRedis("redis")
    .WithDataVolume("smartecommerce-redis-data")
    .WithRedisCommander()
    .WithLifetime(ContainerLifetime.Persistent);

var keycloak = builder.AddKeycloak("keycloak", 8080)
    .WithDataVolume("smartecommerce-keycloak-data")
    .WithLifetime(ContainerLifetime.Persistent);

var sqlServer = builder.AddSqlServer("sqlserver")
    .WithDataVolume("smartecommerce-sqlserver-data")
    .WithLifetime(ContainerLifetime.Persistent);

var umbracoDb = sqlServer.AddDatabase("umbracodb");

// Backend API (Clean Architecture + Scalar + Hangfire + Keycloak + Postgres + Redis)
var apiService = builder.AddDotnetProject("apiservice", "../SmartEcommerce.ApiService/SmartEcommerce.ApiService.csproj")
    .WithReference(appDb)
    .WithReference(hangfireDb)
    .WithReference(redis)
    .WithReference(keycloak)
    .WaitFor(appDb)
    .WaitFor(hangfireDb)
    .WaitFor(redis)
    .WaitFor(keycloak)
    .WithHttpHealthCheck("/health");

// Umbraco CMS 17 (SQL Server)
var cms = builder.AddDotnetProject("cms", "../../cms/SmartEcommerce.Cms/SmartEcommerce.Cms.csproj")
    .WithReference(umbracoDb, "umbracoDbDSN")
    .WaitFor(umbracoDb);

// Angular 22 Frontend
builder.AddJavaScriptApp("webfrontend", "../../frontend/SmartEcommerce.Web", "start")
    .WithNpm(install: true)
    .WithReference(apiService)
    .WithReference(cms)
    .WaitFor(apiService)
    .WithHttpEndpoint(port: 4200, targetPort: 4200, isProxied: false)
    .WithExternalHttpEndpoints();

builder.Build().Run();
