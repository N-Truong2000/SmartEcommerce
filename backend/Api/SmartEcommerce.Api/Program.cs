using Hangfire;
using Scalar.AspNetCore;
using SmartEcommerce.Api.OpenApi;
using SmartEcommerce.Common.Application;
using SmartEcommerce.Common.Infrastructure;
using SmartEcommerce.Common.Presentation.Endpoints;
using SmartEcommerce.Modules.Auth.Infrastructure;
using SmartEcommerce.Modules.Products.Infrastructure;
using SmartEcommerce.Modules.Products.Infrastructure.Persistence;
using SmartEcommerce.Modules.Users.Infrastructure;
using SmartEcommerce.Modules.Users.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Aspire defaults: OpenTelemetry, health checks, service discovery, resilience
builder.AddServiceDefaults();

// Common Clean Architecture layers
builder.Services.AddCommonApplication();
builder.Services.AddCommonInfrastructure(builder.Configuration);

// Business Modules
builder.Services.AddAuthModule(builder.Configuration);
builder.Services.AddProductsModule(builder.Configuration);
builder.Services.AddUsersModule(builder.Configuration);

// Host-level endpoints
builder.Services.AddEndpoints(typeof(Program).Assembly);

// Problem details & OpenAPI (Scalar)
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeProductsDatabaseAsync();
    await app.Services.InitializeUsersDatabaseAsync();

    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("SmartEcommerce API")
            .AddPreferredSecuritySchemes("Bearer");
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
    Service = "SmartEcommerce.Api",
    Docs = "/scalar",
    OpenApi = "/openapi/v1.json",
    Hangfire = "/hangfire",
    Modules = new[] { "Auth", "Products", "Users" }
}))
.WithTags("Meta")
.WithName("GetApiInfo");

app.MapEndpoints();
app.MapDefaultEndpoints();

app.Run();

public partial class Program;
