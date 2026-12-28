using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Scalar.AspNetCore;
using SmartEcommerce.ApiService.Endpoints;
using SmartEcommerce.Application;
using SmartEcommerce.Infrastructure;
using SmartEcommerce.Infrastructure.Auth;

var builder = WebApplication.CreateBuilder(args);

// Aspire defaults: OpenTelemetry, health checks, service discovery, resilience
builder.AddServiceDefaults();

// Clean Architecture layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Problem details & OpenAPI (Scalar)
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

// Keycloak JWT Authentication (configured via Keycloak section)
var keycloak = builder.Configuration
    .GetSection(KeycloakOptions.SectionName)
    .Get<KeycloakOptions>() ?? new KeycloakOptions();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        if (!string.IsNullOrWhiteSpace(keycloak.Authority))
        {
            options.Authority = keycloak.Authority;
        }
        options.Audience = keycloak.Audience;
        options.RequireHttpsMetadata = keycloak.RequireHttpsMetadata;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("SmartEcommerce API");
    });
}

app.UseAuthentication();
app.UseAuthorization();

// Hangfire Dashboard (only expose when Hangfire storage is registered)
var hangfireConnection = builder.Configuration.GetConnectionString("hangfiredb")
    ?? builder.Configuration.GetConnectionString("smartecommercedb")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

if (!string.IsNullOrWhiteSpace(hangfireConnection))
{
    app.UseHangfireDashboard("/hangfire");
}

app.MapGet("/", () => Results.Ok(new
{
    Service = "SmartEcommerce.ApiService",
    Docs = "/scalar",
    OpenApi = "/openapi/v1.json",
    Hangfire = "/hangfire"
}))
.WithTags("Meta")
.WithName("GetApiInfo");

app.MapProductEndpoints();
app.MapJobEndpoints();
app.MapDefaultEndpoints();

app.Run();
