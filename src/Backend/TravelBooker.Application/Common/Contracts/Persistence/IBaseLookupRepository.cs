namespace TravelBooker.Application.Common.Contracts.Persistence
{
    public interface IBaseLookupRepository<TLookupDomain>
    {
        public Task<IEnumerable<TLookupDomain>> GetAllAsync(CancellationToken cancellationToken = default);

        public Task<IEnumerable<TLookupDomain>> GetByIdsAsync(long[] ids, CancellationToken cancellationToken = default);

        public Task<IEnumerable<TLookupDomain>> GetByAbrvsAsync(string[] abrvs, CancellationToken cancellationToken = default);
    }
}
