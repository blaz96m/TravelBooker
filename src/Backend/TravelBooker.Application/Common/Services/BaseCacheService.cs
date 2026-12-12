using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using TravelBooker.Application.Common.Contracts.Services;

namespace TravelBooker.Application.Common.Services
{
    public class BaseCacheService<TCacheItem>(IDistributedCache cache, string sectionKey) : IBaseCacheService<TCacheItem>
    {
        protected readonly string _sectionKey = sectionKey;

        public string GenerateCacheKey(string? key, string? fallback = "")
        {
            if (!String.IsNullOrWhiteSpace(key))
            {
                return $"{_sectionKey}_{key}";
            }

            if (!String.IsNullOrWhiteSpace(fallback))
            {
                return fallback;
            }

            return _sectionKey;
        }

        public async Task SetAsync<TPayload>(string key, TPayload payload, CancellationToken cancellationToken = default)
        {
            var serializedItems = JsonSerializer.SerializeToUtf8Bytes(payload);
            await cache.SetAsync(key, serializedItems, cancellationToken);

        }

        public async Task<TReturn?> TryGetCacheItemAsync<TReturn>(string cacheKey, CancellationToken cancellationToken = default)
        {
            var cacheItem = await cache.GetAsync(cacheKey, cancellationToken);
            if (cacheItem != null)
            {
                return JsonSerializer.Deserialize<TReturn>(cacheItem);
            }
            return default;
        }

        public async Task InvalidateAsync(string? key, CancellationToken cancellationToken = default)
        {
            var cacheKey = !String.IsNullOrWhiteSpace(key) ? key : _sectionKey;
            await cache.RemoveAsync(cacheKey, cancellationToken);
        }

    }
}
