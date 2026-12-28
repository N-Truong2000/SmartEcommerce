var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddDotnetProject("apiservice", "../SmartEcommerce.ApiService/SmartEcommerce.ApiService.csproj")
    .WithHttpHealthCheck("/health");

builder.AddJavaScriptApp("webfrontend", "../../frontend/SmartEcommerce.Web", "start")
    .WithNpm(install: true)
    .WithReference(apiService)
    .WaitFor(apiService)
    .WithHttpEndpoint(port: 4200, targetPort: 4200, isProxied: false)
    .WithExternalHttpEndpoints();

builder.Build().Run();
