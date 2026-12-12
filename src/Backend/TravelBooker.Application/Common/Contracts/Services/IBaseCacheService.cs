namespace TravelBooker.Application.Common.Contracts.Services
{
    public interface IBaseCacheService<TCacheItem>
    {
        string GenerateCacheKey(string? key, string? fallback = "");
        Task InvalidateAsync(string? key, CancellationToken cancellationToken = default);
        Task SetAsync<TPayload>(string key, TPayload payload, CancellationToken cancellationToken = default);
    }
}
