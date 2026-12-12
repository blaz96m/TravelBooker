using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Request;
using TravelBooker.Application.User.Filters;
using TravelBooker.Domain;

namespace TravelBooker.Application.User.Contracts.Repositories
{
    public interface IUserAccountLoginRepository : IBaseRepository<UserAccountLogin>
    {
        Task<bool> UserAccountLoginDataExistsAsync(string email);

        Task<IEnumerable<UserAccountLogin>> FindUserAccountLoginDataAsync(IRequestModel<UserAccountLoginFilter> requestModel, CancellationToken cancellationToken = default);

        Task<UserAccountLogin> CreateUserAccountLoginAsync(UserAccountLogin domainModel, long userAccountRoleId, CancellationToken cancellationToken = default);

        Task<int> VerifyUserAsync(long userAccountLoginId, CancellationToken cancellationToken);
    }
}
