var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddWolverineMessaging();

builder.Services
    .AddApplicationModules(builder.Configuration)
    .AddApiVersioningConfiguration()
    .AddOpenApiAndScalar(builder.Configuration)
    .AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

await app.InitializeModuleDatabasesAsync();
app.UseOpenApiAndScalar();

app.UseAuthentication();
app.UseAuthorization();

app.UseHangfireDashboardIfConfigured();

app.MapVersionedEndpoints();
app.MapDefaultEndpoints();

app.Run();

public partial class Program;
