using Microsoft.EntityFrameworkCore.Storage;
using TravelBooker.Application.Common.Contracts.Request;

namespace TravelBooker.Application.Common.Contracts.Persistence
{
    public interface IBaseRepository<TDomain>
    {
        Task<IEnumerable<TDomain>> GetAllAsync(IRequestModel requestModel, CancellationToken cancellationToken = default);

        Task<TDomain?> GetSingleAsync(long id, IRequestModel requestOptions, CancellationToken cancellationToken = default);

        Task<TDomain> CreateAsync(TDomain domainModel);

        Task<TDomain> CreateAndSaveAsync(TDomain domainModel);

        TDomain Update(TDomain domain);

        Task<TDomain> UpdateAndSaveAsync(TDomain domainModel);

        bool Delete(TDomain domainModel);

        Task<bool> DeleteAndSaveAsync(TDomain domainModel);

        Task SaveAsync(CancellationToken cancellationToken = default);

        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    }
}
