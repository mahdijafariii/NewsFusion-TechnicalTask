using Microsoft.Extensions.Caching.Memory;
using NewsFusion.Application.Interfaces.Cache;

namespace NewsFusion.CrossCutting.Cache;

public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    public MemoryCacheService(IMemoryCache cache) => _cache = cache;

    public Task<T?> GetAsync<T>(string key) => Task.FromResult(_cache.Get<T>(key));

    public Task SetAsync<T>(string key, T value, TimeSpan expiration)
    {
        _cache.Set(key, value, expiration);
        return Task.CompletedTask;
    }
    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }

}
