namespace SmartEcommerce.Common.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCommonApplication(this IServiceCollection services,
                                                          params Assembly[] moduleApplicationAssemblies)
    {
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);

            if (moduleApplicationAssemblies.Length > 0)
            {
                config.RegisterServicesFromAssemblies(moduleApplicationAssemblies);
            }

            config.AddOpenBehavior(typeof(RequestLoggingPipelineBehavior<,>));
        });

        if (moduleApplicationAssemblies.Length > 0)
        {
            services.AddValidatorsFromAssemblies(moduleApplicationAssemblies, includeInternalTypes: true);
        }

        return services;
    }
}
