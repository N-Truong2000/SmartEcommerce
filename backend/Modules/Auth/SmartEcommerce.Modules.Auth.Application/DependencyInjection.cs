using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SmartEcommerce.Modules.Auth.Application.Features.Authentication;

namespace SmartEcommerce.Modules.Auth.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
