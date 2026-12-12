using Microsoft.Extensions.Caching.Distributed;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Services;
using TravelBooker.Domain.Common;

namespace TravelBooker.Application.Common.Services
{
    public abstract class BaseLookupCacheService<TCacheItem>(IDistributedCache cache, string sectionKey, IBaseLookupRepository<TCacheItem> repository) :
    BaseCacheService<TCacheItem>(cache, sectionKey),
    IBaseLookupCacheService<TCacheItem>
    where TCacheItem : BaseDomainLookupModel
    {
        private readonly IBaseLookupRepository<TCacheItem> _repository = repository;
        public async Task<TCacheItem?> GetByIdAsync(long id, string? key, Func<long, Task<TCacheItem>>? customFallback, CancellationToken cancellationToken = default)
        {
            var cacheKey = GenerateCacheKey(key);
            var cacheItems = await TryGetCacheItemAsync<TCacheItem[]>(cacheKey, cancellationToken);
            if (cacheItems != null)
            {
                return cacheItems.FirstOrDefault(x => x.Id == id);
            }
            var dbCollection = await _repository.GetAllAsync(cancellationToken: cancellationToken);
            if (dbCollection.Any())
            {
                await SetAsync(cacheKey, dbCollection, cancellationToken);
            }

            return dbCollection.FirstOrDefault(x => x.Id == id);
        }

        public async Task<TCacheItem[]?> GetAllItemsAsync(string? key = null, Func<Task<IEnumerable<TCacheItem>>>? customFallback = null, CancellationToken cancellationToken = default)
        {
            var cacheKey = GenerateCacheKey(key);
            var cacheItems = await TryGetCacheItemAsync<TCacheItem[]>(cacheKey, cancellationToken);
            if (cacheItems != null && cacheItems.Any())
            {
                return [.. cacheItems];
            }
            var resolvedMethod = customFallback is not null ? customFallback :
            () => _repository.GetAllAsync(cancellationToken);

            var dbItems = await resolvedMethod();
            if (dbItems.Any())
            {
                await SetAsync(cacheKey, dbItems, cancellationToken);
            }
            return dbItems.ToArray();
        }

        public async Task<TCacheItem?> GetByAbrvAsync(string abrv, string? key = null, Func<long, Task<TCacheItem>>? customFallback = null, CancellationToken cancellationToken = default)
        {
            var cacheKey = GenerateCacheKey(key);
            var cacheItems = await TryGetCacheItemAsync<TCacheItem[]>(cacheKey, cancellationToken);
            if (cacheItems != null)
            {
                return cacheItems.FirstOrDefault(x => x.Abrv == abrv);
            }
            var dbCollection = await _repository.GetAllAsync(cancellationToken);
            if (dbCollection.Any())
            {
                await SetAsync(cacheKey, dbCollection, cancellationToken);
            }

            return dbCollection.FirstOrDefault(x => x.Abrv == abrv);
        }

        public async Task<Dictionary<string, TCacheItem>> GetGroupedByAbrvAsync(string[] abrvs, string? key = null, CancellationToken cancellationToken = default)
        {
            var cacheKey = GenerateCacheKey(key);
            var cacheItems = await TryGetCacheItemAsync<TCacheItem[]>(cacheKey, cancellationToken);
            if (cacheItems != null && cacheItems.Any())
            {
                return cacheItems.ToDictionary(x => x.Abrv);
            }
            var dbCollection = await _repository.GetAllAsync(cancellationToken);
            if (dbCollection.Any())
            {
                await SetAsync(cacheKey, dbCollection, cancellationToken);
            }

            return dbCollection.ToDictionary(x => x.Abrv);
        }
    }
}
