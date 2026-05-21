using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Request;
using TravelBooker.Application.User.Filters;
using TravelBooker.Domain;

namespace TravelBooker.Application.User.Contracts.Repositories
{
    public interface IUserLoginRepository : IBaseRepository<UserLogin>
    {
        Task<bool> UserLoginDataExistsAsync(string email);

        Task<IEnumerable<UserLogin>> FindUserLoginDataAsync(IRequestModel<UserLoginFilter> requestModel);
    }
}
