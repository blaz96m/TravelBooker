using Microsoft.EntityFrameworkCore.Storage;
using TravelBooker.Application.Common.Models.Request;

namespace TravelBooker.Application.Common.Contracts.Persistence
{
    public interface IBaseRepository<TDomain>
    {
        Task<IEnumerable<TDomain>> GetAllAsnyc(RequestModel requestModel, CancellationToken cancellationToken = default);

        Task<TDomain?> GetSingleAsync(long id, bool track = false, CancellationToken cancellationToken = default);

        Task<TDomain> CreateAsync(TDomain domainModel, bool commit);

        Task<TDomain> UpdateAsync(TDomain domainModel, bool commit);

        Task<bool> DeleteAsync(TDomain domainModel, bool commit);

        Task SaveAsync(CancellationToken cancellationToken = default);

        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    }
}
