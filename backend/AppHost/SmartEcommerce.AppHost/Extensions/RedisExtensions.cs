namespace SmartEcommerce.AppHost.Extensions;

internal static class RedisExtensions
{
    public static IResourceBuilder<RedisResource> AddRedisInfrastructure(this IDistributedApplicationBuilder builder)
    {
        var password = builder.AddParameter("redis-password", secret: true);

        return builder.AddRedis("redis", port: 6379, password: password)
            .WithDataVolume("smartecommerce-redis-data")
            .WithRedisCommander()
            .WithLifetime(ContainerLifetime.Persistent);
    }
}
