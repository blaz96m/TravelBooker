using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using TravelBooker.Application.Common.Contracts.Services;

namespace TravelBooker.Application.Common.Services
{
    public class BaseCacheService<TCacheItem>(IDistributedCache cache, string sectionKey) : IBaseCacheService<TCacheItem>
    {
        private readonly string _sectionKey = sectionKey;

        private string GenerateCacheKey(string? key, string? fallback = "") => !String.IsNullOrEmpty(key) ? $"{_sectionKey}_{key}" : !String.IsNullOrEmpty(fallback) ? fallback : _sectionKey;

        private async Task SetAsync<TPayload>(string key, TPayload payload, CancellationToken cancellationToken = default)
        {
            var serializedItems = JsonSerializer.SerializeToUtf8Bytes(payload);
            await cache.SetAsync(key, serializedItems, cancellationToken);

        }

        private async Task<TReturn?> TryGetCacheItemAsync<TReturn>(string cacheKey, CancellationToken cancellationToken)
        {
            var cacheItem = await cache.GetAsync(cacheKey, cancellationToken);
            if (cacheItem != null)
            {
                return JsonSerializer.Deserialize<TReturn>(cacheItem);
            }
            return default;
        }
        public async Task<TCacheItem?> GetSingleByIdAsync(long id, Func<long, Task<TCacheItem>> fallback, string? key, CancellationToken cancellationToken = default)
        {
            var fallbackCacheKey = $"{_sectionKey}_{id}";
            var cacheKey = GenerateCacheKey(key, fallbackCacheKey);
            var cacheItem = await TryGetCacheItemAsync<TCacheItem>(cacheKey, cancellationToken);
            if (cacheItem != null)
            {
                return cacheItem;
            }
            var dbItem = await fallback(id);
            if (dbItem != null)
            {
                await SetAsync(cacheKey, dbItem, cancellationToken);
            }

            return dbItem;
        }

        public async Task<TCacheItem[]?> GetAllItemsAsync(Func<Task<IEnumerable<TCacheItem>>> fallback, string? key = null, CancellationToken cancellationToken = default)
        {
            var cacheKey = !String.IsNullOrEmpty(key) ? key : _sectionKey;
            var cacheItems = await TryGetCacheItemAsync<TCacheItem[]>(cacheKey, cancellationToken);
            if (cacheItems != null)
            {
                return [.. cacheItems];
            }
            var dbItems = await fallback();
            if (dbItems.Any())
            {
                await SetAsync(cacheKey, dbItems, cancellationToken);
            }
            return dbItems.ToArray();
        }

        public async Task InvalidateAsync(string? key, CancellationToken cancellationToken = default)
        {
            var cacheKey = !String.IsNullOrWhiteSpace(key) ? key : _sectionKey;
            await cache.RemoveAsync(cacheKey, cancellationToken);
        }

    }
}
