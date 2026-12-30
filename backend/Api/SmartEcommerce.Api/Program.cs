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

// API Versioning (configured via IConfigureOptions)
builder.Services.ConfigureOptions<ConfigureApiVersioningOptions>();
builder.Services.ConfigureOptions<ConfigureApiExplorerOptions>();
builder.Services.AddApiVersioning().AddApiExplorer();

var apiVersions = builder.Configuration.GetSection("ApiVersions").Get<string[]>() ?? ["v1", "v2"];

// Problem details & OpenAPI (Scalar)
builder.Services.AddProblemDetails();
builder.Services
    .AddOptions<ScalarOptions>()
    .BindConfiguration("Scalar")
    .PostConfigure(options => options.AddDocuments(apiVersions))
    .ValidateDataAnnotations()
    .ValidateOnStart();

foreach (var version in apiVersions)
{
    var documentName = version;
    builder.Services.AddOpenApi(documentName, options =>
    {
        options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        options.ShouldInclude = description =>
            string.Equals(description.GroupName, documentName, StringComparison.OrdinalIgnoreCase);
    });
}

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeProductsDatabaseAsync();
    await app.Services.InitializeUsersDatabaseAsync();

    app.MapOpenApi();
    app.MapScalarApiReference();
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
    Docs = "/scalar/v1",
    OpenApi = "/openapi/v1.json",
    Versions = apiVersions,
    Hangfire = "/hangfire",
    Modules = new[] { "Auth", "Products", "Users" }
}))
.WithTags("Meta")
.WithName("GetApiInfo");

var apiVersionSet = app.NewApiVersionSet();
foreach (var version in apiVersions)
{
    if (ApiVersionParser.Default.TryParse(version.TrimStart('v', 'V'), out var apiVersion))
    {
        apiVersionSet.HasApiVersion(apiVersion);
    }
}

var versionedGroup = app.MapGroup("/api/v{version:apiVersion}")
    .WithApiVersionSet(apiVersionSet.ReportApiVersions().Build());

app.MapEndpoints(versionedGroup);
app.MapDefaultEndpoints();

app.Run();

public partial class Program;
