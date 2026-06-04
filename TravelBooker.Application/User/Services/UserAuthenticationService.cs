using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TravelBooker.Application.Common.Config;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Enums;
using TravelBooker.Application.Common.Models.Request;
using TravelBooker.Application.Common.Models.Response;
using TravelBooker.Application.Common.Utils;
using TravelBooker.Application.User.Constants;
using TravelBooker.Application.User.Contracts.Facades;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Application.User.Dto;
using TravelBooker.Application.User.Mapping;
using TravelBooker.Domain;

namespace TravelBooker.Application.User.Services
{
    public class UserAuthenticationService(
        IUserAccountLoginRepository userAccountLoginRepository,
        IPasswordHasher<UserAccountLogin> passwordHasher,
        ILoggerService loggerService,
        IUserAuthenticationServiceFacade serviceFacade,
        IOptions<JwtConfig> jwtConfig
        ) : IUserAuthenticationService
    {

        private SigningCredentials GetSigningCredentials()
        {
            var key = Encoding.UTF8.GetBytes(jwtConfig.Value.PrivateKey);
            var secret = new SymmetricSecurityKey(key);

            return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
        }
        /*
        public Task<string> CreateToken()
        {
            var signingCredentials = GetSigningCredentials();
        }*/

        public async Task<Result> RegisterUser(UserAccountLoginDto UserAccountLoginDto)
        {
            var userEmailExists = await userAccountLoginRepository.UserAccountLoginDataExistsAsync(UserAccountLoginDto.Email);
            if (userEmailExists)
            {
                return ResponseHelpers.GenerateFailedResult(ErrorType.Conflict, UserErrorMessages.UserEmailAlreadyExists);
            }
            var domainModel = UserAccountLoginDomainMapper.ToDomain(UserAccountLoginDto);

            var hashedPassword = passwordHasher.HashPassword(domainModel, domainModel.Password);
            domainModel.Password = hashedPassword;

            UserAccountLogin? createdUser;
            string? verificationToken;

            await using var transaction = await userAccountLoginRepository.BeginTransactionAsync();
            try
            {
                createdUser = await userAccountLoginRepository.CreateAndSaveAsync(domainModel);
                verificationToken = await serviceFacade.CreateOrUpdateAccountVerificationTokenAsync
                (
                    createdUser.Id
                );
                await transaction.CommitAsync();

            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }

            var emailResult = await serviceFacade.SendAccountVerificationEmailAsync(createdUser.Email, verificationToken);

            if (!emailResult.IsSuccess)
            {
                loggerService.LogError($"Failed to send verification link for created user with id: {createdUser.Id}");
            }
            return Result.Success;
        }

        public async Task<Result> VerifyUserAccountFromConformationToken(string token)
        {
            await using var transaction = await userAccountLoginRepository.BeginTransactionAsync();
            try
            {
                var userDetailsResult = await serviceFacade.ResolveAccountVerificationTokenAsync(token);
                if (!userDetailsResult.IsSuccess)
                {
                    var error = userDetailsResult.Error;
                    // Commit to persist any stale token cleanup that may have been staged
                    await transaction.CommitAsync();
                    return ResponseHelpers.GenerateFailedResult(error.Type, error.Message);
                }

                var userId = TokenHelpers.ParseUserIdFromDecryptedToken(userDetailsResult.Value!);
                var userAccountLoginData = await userAccountLoginRepository.GetSingleAsync(userId, new RequestModel());
                if (userAccountLoginData is null)
                {
                    var message = $"User profile not found for specified verification token. User Profile Id: {userId}";
                    loggerService.LogError(message);
                    throw new Exception(message);
                }
                userAccountLoginData.IsVerified = true;
                userAccountLoginRepository.Update(userAccountLoginData);
                await userAccountLoginRepository.SaveAsync();
                await transaction.CommitAsync();
                return Result.Success;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
