using TravelBooker.Application.Common.Models.Response;
using TravelBooker.Application.User.Dto;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Contracts.Services
{
    public interface IUserAccountTokenService
    {
        /// <summary>
        /// Tries to resolve the provided user token for the specified token type.
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        Task<Result<string[]>> ResolveUserTokenAsync(string token, UserAccountTokenType userAccountTokenType, string sectionIdentifier);

        /// <summary>
        /// Creates or updates the User Account Token.
        /// Creates when an entry with the unique combination of userAccountLoginId and userAccountTokenType is not found in the database.
        /// Updates when an entry with the unique combination of userAccountLoginId and userAccountTokenType already exists in the database.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<string> CreateOrUpdateUserTokenAsync(UserAccountTokenCreateDto dto);

    }
}
