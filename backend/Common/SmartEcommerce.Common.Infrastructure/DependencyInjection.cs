namespace SmartEcommerce.Common.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCommonInfrastructure(this IServiceCollection services,
                                                             IConfiguration configuration)
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<IEventBus, WolverineEventBus>();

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
