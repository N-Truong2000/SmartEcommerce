using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartEcommerce.Application.Abstractions.Caching;
using SmartEcommerce.Application.Abstractions.Jobs;
using SmartEcommerce.Application.Abstractions.Persistence;
using SmartEcommerce.Infrastructure.Auth;
using SmartEcommerce.Infrastructure.Caching;
using SmartEcommerce.Infrastructure.Jobs;
using SmartEcommerce.Infrastructure.Persistence;

namespace SmartEcommerce.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // PostgreSQL (EF Core)
        var postgresConnection = configuration.GetConnectionString("smartecommercedb")
            ?? configuration.GetConnectionString("DefaultConnection");

        if (!string.IsNullOrWhiteSpace(postgresConnection))
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(postgresConnection));

            services.AddScoped<IApplicationDbContext>(sp =>
                sp.GetRequiredService<ApplicationDbContext>());
        }

        // Redis distributed cache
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

        // Keycloak options
        services.Configure<KeycloakOptions>(configuration.GetSection(KeycloakOptions.SectionName));

        return services;
    }
}
