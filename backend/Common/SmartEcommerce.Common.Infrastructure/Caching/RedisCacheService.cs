namespace SmartEcommerce.Common.Infrastructure.Caching;

internal sealed class RedisCacheService(IDistributedCache cache) : ICacheService
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<T?> GetAsync<T>(string key,
                                      CancellationToken cancellationToken = default)
    {
        var payload = await cache.GetStringAsync(key, cancellationToken);
        return string.IsNullOrEmpty(payload)
            ? default
            : JsonSerializer.Deserialize<T>(payload, SerializerOptions);
    }

    public async Task SetAsync<T>(string key,
                                  T value,
                                  TimeSpan? absoluteExpiration = null,
                                  CancellationToken cancellationToken = default)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = absoluteExpiration ?? TimeSpan.FromMinutes(10)
        };

        var payload = JsonSerializer.Serialize(value, SerializerOptions);
        await cache.SetStringAsync(key, payload, options, cancellationToken);
    }

    public Task RemoveAsync(string key,
                            CancellationToken cancellationToken = default)
        => cache.RemoveAsync(key, cancellationToken);
}
