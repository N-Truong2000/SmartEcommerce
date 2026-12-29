using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace SmartEcommerce.Common.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCommonApplication(
        this IServiceCollection services,
        params Assembly[] moduleApplicationAssemblies)
    {
        if (moduleApplicationAssemblies.Length > 0)
        {
            services.AddValidatorsFromAssemblies(moduleApplicationAssemblies, includeInternalTypes: true);
        }

        return services;
    }
}
