using TravelBooker.Application.Common.Models.Response;
using TravelBooker.Application.User.Dto;
using TravelBooker.Domain;

namespace TravelBooker.Application.User.Contracts.Services
{
    public interface IUserAuthenticationService
    {
        public Task<Result> RegisterUser(UserAccountRegisterDto registerDto);

        public Task<Result> VerifyUserAccountFromConfirmationToken(string token);

        string CreateToken(UserAccountLogin userAccountLogin);

        Task<Result<UserAccountLogin>> TryGetUserFromCredentialsAsync(UserAccountLoginDto loginCredentials);

    }
}
