using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;


namespace MicroserviceApp.Application.Services
{
    public class CacheService
    {
        private readonly IDistributedCache _cache;

        public CacheService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<T?> GetAllAsync<T>(string key)
        {
            var cachedData = await _cache.GetStringAsync(key);
            if (string.IsNullOrEmpty(cachedData)) return default;

            return JsonSerializer.Deserialize<T>(cachedData);
        }

        public async Task SetAsync<T>(string key, T data, TimeSpan? expiration = null)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(10)
            };

            var serializedData = JsonSerializer.Serialize(data);
            await _cache.SetStringAsync(key, serializedData, options);
            await TrackKeyAsync(key);
        }

        public async Task RemoveAsync(string key)
        {
            await _cache.RemoveAsync(key);
        }

        public async Task RemoveByPrefixAsync(string prefix)
        {
            var trackedKey = $"tracked:{prefix}";
            var keys = await GetAllAsync<List<string>>(trackedKey) ?? new List<string>();

            foreach (var key in keys)
            {
                await RemoveAsync(key);
            }
            await RemoveAsync(trackedKey);
        }

        private async Task TrackKeyAsync(string key)
        {
            var prefix = key.Split(':')[0] + ":" + key.Split(':')[1];
            var trackedKeys = await GetAllAsync<List<string>>($"tracked:{prefix}")
                ?? new List<string>();

            if (!trackedKeys.Contains(key))
            {
                trackedKeys.Add(key);
                var options = new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                };
                await _cache.SetStringAsync($"tracked:{prefix}",
                    JsonSerializer.Serialize(trackedKeys), options);
            }
        }
    }
}
