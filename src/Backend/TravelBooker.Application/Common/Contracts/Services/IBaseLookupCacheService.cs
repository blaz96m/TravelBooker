using TravelBooker.Domain.Common;

namespace TravelBooker.Application.Common.Contracts.Services
{
    public interface IBaseLookupCacheService<TCacheItem> : IBaseCacheService<TCacheItem> where TCacheItem : BaseDomainLookupModel
    {
        Task<TCacheItem?> GetByIdAsync(long id, string? key = null, Func<long, Task<TCacheItem>>? customFallback = null, CancellationToken cancellationToken = default);

        Task<TCacheItem?> GetByAbrvAsync(string abrv, string? key = null, Func<long, Task<TCacheItem>>? customFallback = null, CancellationToken cancellationToken = default);

        Task<TCacheItem[]?> GetAllItemsAsync(string? key = null, Func<Task<IEnumerable<TCacheItem>>>? customFallback = null, CancellationToken cancellationToken = default);

        Task<Dictionary<string, TCacheItem>> GetGroupedByAbrvAsync(string[] abrvs, string? key = null, CancellationToken cancellationToken = default);
    }
}
