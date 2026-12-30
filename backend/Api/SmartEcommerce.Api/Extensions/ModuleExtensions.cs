namespace SmartEcommerce.Api.Extensions;

internal static class ModuleExtensions
{
<<<<<<< HEAD
    public static IServiceCollection AddApplicationModules(
        this IServiceCollection services,
        IConfiguration configuration)
=======
    public static IServiceCollection AddApplicationModules(this IServiceCollection services,
                                                           IConfiguration configuration)
>>>>>>> 08fdb18 (feat: Implement CQRS + outbox pattern whith  WolverineFx)
    {
        services.AddCommonApplication();
        services.AddCommonInfrastructure(configuration);

        services.AddAuthModule(configuration);
        services.AddProductsModule(configuration);
        services.AddUsersModule(configuration);

        services.AddEndpoints(typeof(Program).Assembly);

        return services;
    }

    public static async Task InitializeModuleDatabasesAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        await app.Services.InitializeProductsDatabaseAsync();
        await app.Services.InitializeUsersDatabaseAsync();
    }
}
