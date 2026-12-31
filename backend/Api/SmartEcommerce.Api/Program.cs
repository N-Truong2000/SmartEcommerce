var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddWolverineMessaging();

builder.Services
    .AddApplicationModules(builder.Configuration)
    .AddApiVersioningConfiguration()
    .AddOpenApiAndScalar(builder.Configuration)
    .AddProblemDetails(options =>
    {
        options.CustomizeProblemDetails = context =>
        {
            if (!builder.Environment.IsDevelopment())
            {
                return;
            }

            var exception = context.Exception
                ?? context.HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error;

            if (exception is not null)
            {
                context.ProblemDetails.Detail = exception.Message;
                context.ProblemDetails.Extensions["exceptionType"] = exception.GetType().FullName;
            }
        };
    });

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
