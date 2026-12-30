namespace SmartEcommerce.Modules.Users.Infrastructure;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services,
                                                    IConfiguration configuration)
    {
        services.AddUsersApplication();
        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        var postgresConnection = configuration.GetConnectionString("smartecommercedb")
            ?? configuration.GetConnectionString("DefaultConnection");

        if (!string.IsNullOrWhiteSpace(postgresConnection))
        {
            services.AddDbContextWithWolverineIntegration<UsersDbContext>(options =>
                options.UseNpgsql(postgresConnection, npgsql =>
                    npgsql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Users)));
        }

        services.AddScoped<IUsersDbContext, WolverineUsersDbContext>();

        services.AddTransient<KeycloakAuthDelegatingHandler>();
        services.AddHttpClient<KeycloakAdminClient>()
            .AddHttpMessageHandler<KeycloakAuthDelegatingHandler>();

        services.AddTransient<IIdentityProviderService, KeycloakIdentityProviderService>();
        services.AddScoped<IUsersModuleApi, UsersModuleApi>();

        return services;
    }
}
