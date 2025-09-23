using Microsoft.Extensions.Caching.Memory;
using NewsFusion.Application.Interfaces.Cache;

namespace NewsFusion.CrossCutting.Cache;

public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    public MemoryCacheService(IMemoryCache cache) => _cache = cache;
    private readonly List<string> _allKeys = new List<string>();


    public Task<T?> GetAsync<T>(string key) => Task.FromResult(_cache.Get<T>(key));

    public Task SetAsync<T>(string key, T value, TimeSpan expiration)
    {
        _cache.Set(key, value, expiration);
        if(!_allKeys.Contains(key))
            _allKeys.Add(key);
        return Task.CompletedTask;
    }
    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }
    public Task ClearAllCache()
    {
        foreach(var key in _allKeys)
            _cache.Remove(key);

        _allKeys.Clear();
        return Task.CompletedTask;
    }

}
