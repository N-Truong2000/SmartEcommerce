namespace SmartEcommerce.Api.Extensions;

internal static class HangfireExtensions
{
    public static WebApplication UseHangfireDashboardIfConfigured(this WebApplication app)
    {
        var hangfireConnection = app.Configuration.GetConnectionString("hangfiredb")
            ?? app.Configuration.GetConnectionString("smartecommercedb")
            ?? app.Configuration.GetConnectionString("DefaultConnection");

        if (!string.IsNullOrWhiteSpace(hangfireConnection))
        {
            app.UseHangfireDashboard("/hangfire");
        }

        return app;
    }
}
