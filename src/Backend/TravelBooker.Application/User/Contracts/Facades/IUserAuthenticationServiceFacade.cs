using TravelBooker.Application.Common.Models.Response;

namespace TravelBooker.Application.User.Contracts.Facades
{
    public interface IUserAuthenticationServiceFacade
    {
        public Task<string> CreateOrUpdateAccountVerificationTokenAsync(long userAccountLoginId);

        Task<Result<string[]>> ResolveAccountVerificationTokenAsync(string token);

        Task<Result> SendAccountVerificationEmailAsync(string accountEmail, string confirmationLink);

        Task<bool> IsUserRoleIdValidForRegistration(long userAccountRoleId, List<string> rolesAllowedForRegularRegistration, CancellationToken cancellationToken = default);

    }
}
