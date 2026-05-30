using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Request;
using TravelBooker.Application.User.Filters;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Contracts.Repositories
{
    public interface IUserAccountTokenRepository : IBaseRepository<UserAccountToken>
    {
        Task<IEnumerable<UserAccountToken>> FindTokenEntryAsync(IRequestModel<UserAccountTokenFilter> requestDetails);
    }
}
