namespace TravelBooker.Application.Common.Contracts.Services
{
    public interface IBaseCacheService<TCacheItem>
    {
        public Task<TCacheItem?> GetSingleByIdAsync(long id, Func<long, Task<TCacheItem>> fallback, string? key, CancellationToken cancellationToken = default);

        public Task<TCacheItem[]?> GetAllItemsAsync(Func<Task<IEnumerable<TCacheItem>>> fallback, string? key, CancellationToken cancellationToken = default);

        public Task InvalidateAsync(string? key, CancellationToken cancellationToken = default);

    }
}
