using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartEcommerce.Common.Presentation.Endpoints;
using SmartEcommerce.Modules.Auth.Application;
using SmartEcommerce.Modules.Auth.Application.Abstractions;
using SmartEcommerce.Modules.Auth.Contracts;
using SmartEcommerce.Modules.Auth.Infrastructure.Identity;
using SmartEcommerce.Modules.Auth.Infrastructure.PublicApi;

namespace SmartEcommerce.Modules.Auth.Infrastructure;

public static class AuthModule
{
    public static IServiceCollection AddAuthModule(
        this IServiceCollection services,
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
