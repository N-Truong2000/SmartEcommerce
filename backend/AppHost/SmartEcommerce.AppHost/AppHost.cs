using SmartEcommerce.AppHost.Extensions;

var builder = DistributedApplication.CreateBuilder(args);

// Infrastructure
var postgres = builder.AddPostgresInfrastructure();
var redis = builder.AddRedisInfrastructure();
var keycloak = builder.AddKeycloakInfrastructure();
var sqlServer = builder.AddSqlServerInfrastructure();

// Services
var apiService = builder.AddApiService(postgres, redis, keycloak);
var cms = builder.AddCmsService(sqlServer);
builder.AddWebFrontend(apiService, cms);

builder.Build().Run();
