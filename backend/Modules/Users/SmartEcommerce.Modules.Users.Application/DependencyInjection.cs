using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SmartEcommerce.Modules.Users.Application.Features.Users;

namespace SmartEcommerce.Modules.Users.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddUsersApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, includeInternalTypes: true);
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}
