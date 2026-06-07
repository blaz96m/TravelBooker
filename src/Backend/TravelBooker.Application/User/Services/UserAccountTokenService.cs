using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Enums;
using TravelBooker.Application.Common.Extensions;
using TravelBooker.Application.Common.Models.Request;
using TravelBooker.Application.Common.Models.Response;
using TravelBooker.Application.Common.Utils;
using TravelBooker.Application.User.Constants;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Application.User.Dto;
using TravelBooker.Application.User.Filters;
using TravelBooker.Application.User.Mapping;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Services
{
    public class UserAccountTokenService(
        IUserAccountTokenRepository repository,
        IDataEncryptionService dataEncryptionService
        ) : IUserAccountTokenService
    {

        private enum TokenValidationOutcome { Valid, TokenEntryDoesNotExist, TokenMismatch, ExpiredButPresent }
        public async Task<string> CreateOrUpdateUserTokenAsync(UserAccountTokenCreateDto dto)
        {
            var token = dataEncryptionService.CreateEncryptedToken(dto.TokenSectionName, dto.UserAccountLoginId.ToString(), dto.AdditionalTokenPayload, dto.ExpiryDate);

            var domainModel = UserAccountTokenMapper.ToDomain(dto);
            domainModel.Token = token;

            var existingUserTokenEntry = await FindUserTokenAsync(domainModel.UserAccountLoginId, domainModel.TokenType);
            if (existingUserTokenEntry is not null)
            {
                existingUserTokenEntry.Token = domainModel.Token;
                existingUserTokenEntry.ExpiryDate = domainModel.ExpiryDate;
                existingUserTokenEntry.UserAccountLoginId = domainModel.UserAccountLoginId;
                await repository.UpdateAndSaveAsync(existingUserTokenEntry);
            }
            else
            {
                await repository.CreateAndSaveAsync(domainModel);
            }
            return token;
        }

        public async Task<Result<string[]>> ResolveUserTokenAsync(string token, UserAccountTokenType userAccountTokenType, string sectionIdentifier)
        {
            var userDetails = dataEncryptionService.DecryptToken(sectionIdentifier, token, isTimeLimited: true);
            if (userDetails is null || userDetails.IsEmpty())
            {
                return ResponseHelpers.GenerateFailedResult<string[]>(ErrorType.NotFound, UserErrorMessages.TokenExpired);
            }

            var userAccountLoginId = TokenHelpers.ParseUserIdFromDecryptedToken(userDetails);
            var tokenEntry = await FindUserTokenAsync(userAccountLoginId, userAccountTokenType);

            var validationResult = ValidateTokenEntry(tokenEntry, token);

            if (validationResult != TokenValidationOutcome.Valid)
            {
                return await HandleTokenValidationError(validationResult, userAccountTokenType, userAccountLoginId, tokenEntry);
            }

            await ExpireToken(tokenEntry!);

            return Result<string[]>.Success(userDetails);
        }

        private async Task<Result<string[]>> HandleTokenValidationError(TokenValidationOutcome validationOutcome, UserAccountTokenType tokenTypeInt, long userAccountLoginId, UserAccountToken? tokenEntry)
        {
            switch (validationOutcome)
            {
                case TokenValidationOutcome.TokenMismatch:
                    return ResponseHelpers.GenerateFailedResult<string[]>(ErrorType.NotFound, UserErrorMessages.TokenExpired);
                case TokenValidationOutcome.TokenEntryDoesNotExist:
                    var tokenType = tokenTypeInt.ToString();
                    // TODO: THROW A CUSTOM EXCEPTION HERE
                    return ResponseHelpers.GenerateFailedResult<string[]>(
                    ErrorType.InternalError,
                    UserErrorMessages.TokenEntryNotFound(userAccountLoginId.ToString(), tokenType)
                    );
                case TokenValidationOutcome.ExpiredButPresent:
                    await ExpireToken(tokenEntry!);
                    return ResponseHelpers.GenerateFailedResult<string[]>(ErrorType.NotFound, UserErrorMessages.TokenExpired);
                default:
                    throw new ArgumentException($"Unhandled {nameof(TokenValidationOutcome)} provided!");
            }
        }

        private static TokenValidationOutcome ValidateTokenEntry(UserAccountToken? tokenEntry, string token)
        {
            if (tokenEntry is null)
            {
                return TokenValidationOutcome.TokenEntryDoesNotExist;
            }
            if (tokenEntry.Token != token)
            {
                return TokenValidationOutcome.TokenMismatch;
            }
            if (tokenEntry.ExpiryDate < DateTime.UtcNow)
            {
                return TokenValidationOutcome.ExpiredButPresent;
            }
            return TokenValidationOutcome.Valid;
        }

        private async Task ExpireToken(UserAccountToken userAccountToken)
        {
            userAccountToken.Token = null;
            userAccountToken.ExpiryDate = null;
            await repository.UpdateAndSaveAsync(userAccountToken);
        }

        private async Task<UserAccountToken?> FindUserTokenAsync(long userAccountLoginId, UserAccountTokenType tokenType)
        {
            var filter = new UserAccountTokenFilter
            {
                UserAccountLoginId = userAccountLoginId,
                TokenType = tokenType,

            };
            var requestOptions = new RequestModel<UserAccountTokenFilter>
            {
                Filter = filter
            };
            return (await repository.FindTokenEntryAsync(requestOptions)).FirstOrDefault();
        }

    }
}

