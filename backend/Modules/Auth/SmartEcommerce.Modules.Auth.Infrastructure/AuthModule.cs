namespace SmartEcommerce.Modules.Auth.Infrastructure;

public static class AuthModule
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services,
                                                   IConfiguration configuration)
    {
        services.AddAuthApplication();
        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        services.AddHttpClient<KeycloakAuthClient>();
        services.AddTransient<IAuthIdentityProvider, KeycloakAuthIdentityProvider>();
        services.AddScoped<IAuthModuleApi, AuthModuleApi>();

        return services;
    }
}
