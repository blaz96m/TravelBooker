using TravelBooker.Application.Common.Models.Response;
using TravelBooker.Application.User.Dto;
using TravelBooker.Domain;

namespace TravelBooker.Application.User.Contracts.Services
{
    public interface IUserAuthenticationService
    {
        public Task<Result> RegisterUser(UserAccountRegisterDto registerDto, bool isAdministrator = false, CancellationToken cancellationToken = default);

        public Task<Result> VerifyUserAccountFromConfirmationToken(string token, CancellationToken cancellationToken = default);

        public Task InvalidateAndResendVerificationTokenAsync(string userEmail, CancellationToken cancellationToken = default);

        string CreateToken(UserAccountLogin userAccountLogin);

        Task<Result<UserAccountLogin>> TryGetUserFromCredentialsAsync(UserAccountLoginDto loginCredentials);

    }
}
