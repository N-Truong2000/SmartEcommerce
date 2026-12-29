using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartEcommerce.Common.Application.Caching;
using SmartEcommerce.Common.Application.Clock;
using SmartEcommerce.Common.Application.EventBus;
using SmartEcommerce.Common.Application.Jobs;
using SmartEcommerce.Common.Infrastructure.Auth;
using SmartEcommerce.Common.Infrastructure.Caching;
using SmartEcommerce.Common.Infrastructure.Clock;
using SmartEcommerce.Common.Infrastructure.EventBus;
using SmartEcommerce.Common.Infrastructure.Jobs;

namespace SmartEcommerce.Common.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCommonInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<IEventBus, InMemoryEventBus>();

        // Redis distributed cache (fallback to in-memory cache when Redis is not configured)
        var redisConnection = configuration.GetConnectionString("redis");
        if (!string.IsNullOrWhiteSpace(redisConnection))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
                options.InstanceName = "SmartEcommerce:";
            });
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        services.AddScoped<ICacheService, RedisCacheService>();

        // Hangfire (PostgreSQL storage)
        var postgresConnection = configuration.GetConnectionString("smartecommercedb")
            ?? configuration.GetConnectionString("DefaultConnection");

        var hangfireConnection = configuration.GetConnectionString("hangfiredb")
            ?? postgresConnection;

        if (!string.IsNullOrWhiteSpace(hangfireConnection))
        {
            services.AddHangfire(config => config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UsePostgreSqlStorage(options =>
                    options.UseNpgsqlConnection(hangfireConnection)));

            services.AddHangfireServer();
        }

        services.AddScoped<ISampleBackgroundJob, SampleBackgroundJob>();

        // Keycloak JWT Authentication & Authorization
        services.AddKeycloakAuthentication(configuration);

        return services;
    }
}
