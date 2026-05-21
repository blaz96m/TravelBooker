using Microsoft.AspNetCore.Identity;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Services;
using TravelBooker.Application.Common.Enums;
using TravelBooker.Application.Common.Models;
using TravelBooker.Application.Common.Models.Response;
using TravelBooker.Application.Common.Utils;
using TravelBooker.Application.User.Constants;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Application.User.Dto;
using TravelBooker.Application.User.Mapping;
using TravelBooker.Domain;

namespace TravelBooker.Application.User.Services
{
    public class UserAuthenticationService(
        IUserLoginRepository userLoginRepository,
        IPasswordHasher<UserLogin> passwordHasher,
        IDataEncryptionService dataEncryptionService,
        ILoggerService loggerService,
        IEmailService emailService
        ) : IUserAuthenticationService
    {
        private readonly IUserLoginRepository _userLoginRepository = userLoginRepository;
        private readonly IPasswordHasher<UserLogin> _passwordHasher = passwordHasher;
        private readonly IDataEncryptionService _dataEncryptionService = dataEncryptionService;
        private readonly ILoggerService _loggerService = loggerService;
        private readonly IEmailService _emailService = emailService;

        private const string _emailVerificationTokenIdentifier = "EmailVerification";

        private string GenerateAccountVerificationLink(UserLogin userLoginData)
        {
            var verificationToken = _dataEncryptionService.CreateTimeLimitedEncryptionKey(
                _emailVerificationTokenIdentifier, [userLoginData.Id.ToString(), userLoginData.Email], TimeSpan.FromDays(13)
                );
            // ONLY TEMPORARY LINK
            return $"https://localhost:5001/api/account-verification?verificationToken={verificationToken}";
        }

        private (long, string) ExtractUserDetailsFromDecryptedToken(string[] userDetails, string token)
        {
            var userIdParam = userDetails[0];
            var userEmail = userDetails[1];
            var isUserIdParsed = long.TryParse(userIdParam, out long parsedUserId);
            if (!isUserIdParsed)
            {
                throw new Exception($"Invalid verification token configuration. Could not parse user id {userIdParam} from token {token}");
            }
            return (parsedUserId, userEmail);

        }

        public async Task<Result> RegisterUser(UserLoginDto userLoginDto)
        {
            var userEmailExists = await _userLoginRepository.UserLoginDataExistsAsync(userLoginDto.Email);
            if (userEmailExists)
            {
                return ResponseHelpers.GenerateFailedResult(ErrorType.Conflict, UserErrorMessages.UserEmailAlreadyExists);
            }
            var mapper = new UserLoginDomainMapper();
            var domainModel = mapper.ToDomain(userLoginDto);

            var hashedPassword = _passwordHasher.HashPassword(domainModel, domainModel.Password);
            domainModel.Password = hashedPassword;


            var createdUser = await _userLoginRepository.CreateAsync(domainModel, false);
            var conformationLink = GenerateAccountVerificationLink(createdUser);
            await _userLoginRepository.SaveAsync();
            var emailToSend = new EmailDetails
            {
                Subject = "Account Verification",
                HtmlBody = $"Please verify your account by clicking on the following link: {conformationLink}",
                ToEmail = createdUser.Email,
            };
            var emailResult = await _emailService.SendEmailAsync(emailToSend);
            if (!emailResult.IsSuccess)
            {
                _loggerService.LogError($"Failed to send verification link for created user with id: {createdUser.Id}");
            }
            return Result.Success;
        }

        public async Task<Result> VerifyUserAccountFromConformationToken(string token)
        {
            var userDetails = _dataEncryptionService.DecryptKey(_emailVerificationTokenIdentifier, token);
            if (userDetails is null)
            {
                return ResponseHelpers.GenerateFailedResult(ErrorType.NotFound, UserErrorMessages.UserRegistrationVerificationTokenExpired);
            }

            var (userId, _) = ExtractUserDetailsFromDecryptedToken(userDetails, token);

            var userLoginData = await _userLoginRepository.GetSingleAsync(userId, false);
            if (userLoginData is null)
            {
                _loggerService.LogError($"User profile not found for specified verification token. User Profile Id: {userId}");
                return ResponseHelpers.GenerateFailedResult(ErrorType.NotFound, UserErrorMessages.UserRegistrationVerificationTokenExpired);
            }

            userLoginData.IsVerified = true;
            await _userLoginRepository.UpdateAsync(userLoginData, true);
            return Result.Success;

        }
    }
}
