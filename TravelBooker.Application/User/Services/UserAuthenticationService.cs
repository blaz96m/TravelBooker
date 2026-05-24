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
        IUserAccountLoginRepository UserAccountLoginRepository,
        IPasswordHasher<UserAccountLogin> passwordHasher,
        IDataEncryptionService dataEncryptionService,
        ILoggerService loggerService,
        IEmailService emailService
        ) : IUserAuthenticationService
    {
        private readonly IUserAccountLoginRepository _UserAccountLoginRepository = UserAccountLoginRepository;
        private readonly IPasswordHasher<UserAccountLogin> _passwordHasher = passwordHasher;
        private readonly IDataEncryptionService _dataEncryptionService = dataEncryptionService;
        private readonly ILoggerService _loggerService = loggerService;
        private readonly IEmailService _emailService = emailService;

        private string GenerateAccountVerificationLink(UserAccountLogin UserAccountLoginData)
        {
            var verificationToken = _dataEncryptionService.CreateTimeLimitedEncryptionKey(
                TokenIdentifiers.EmailVerification, [UserAccountLoginData.Id.ToString()], TimeSpan.FromDays(1)
                );
            // ONLY A TEMPORARY LINK
            return $"http://localhost:8080/api/user-account/verify-conformation?verificationToken={verificationToken}";
        }

        private long ParseUserIdFromDecryptedToken(string[] userDetails, string token)
        {
            var userIdParam = userDetails[0];
            var isUserIdParsed = long.TryParse(userIdParam, out long parsedUserId);
            if (!isUserIdParsed)
            {
                throw new Exception($"Invalid verification token configuration. Could not parse user id {userIdParam} from token {token}");
            }
            return parsedUserId;

        }

        public async Task<Result> RegisterUser(UserAccountLoginDto UserAccountLoginDto)
        {
            var userEmailExists = await _UserAccountLoginRepository.UserAccountLoginDataExistsAsync(UserAccountLoginDto.Email);
            if (userEmailExists)
            {
                return ResponseHelpers.GenerateFailedResult(ErrorType.Conflict, UserErrorMessages.UserEmailAlreadyExists);
            }
            var mapper = new UserAccountLoginDomainMapper();
            var domainModel = mapper.ToDomain(UserAccountLoginDto);

            var hashedPassword = _passwordHasher.HashPassword(domainModel, domainModel.Password);
            domainModel.Password = hashedPassword;

            UserAccountLogin? createdUser;
            string? conformationLink;

            await using var transaction = await _UserAccountLoginRepository.BeginTransactionAsync();
            try
            {
                createdUser = await _UserAccountLoginRepository.CreateAsync(domainModel, true);
                conformationLink = GenerateAccountVerificationLink(createdUser);
                await transaction.CommitAsync();

            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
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
            var userDetails = _dataEncryptionService.DecryptKey(TokenIdentifiers.EmailVerification, token);
            if (userDetails is null)
            {
                return ResponseHelpers.GenerateFailedResult(ErrorType.NotFound, UserErrorMessages.UserRegistrationVerificationTokenExpired);
            }

            var userId = ParseUserIdFromDecryptedToken(userDetails, token);


            var UserAccountLoginData = await _UserAccountLoginRepository.GetSingleAsync(userId, false);
            if (UserAccountLoginData is null)
            {
                var message = $"User profile not found for specified verification token. User Profile Id: {userId}";
                _loggerService.LogError(message);
                throw new Exception(message);
            }
            if (UserAccountLoginData.IsVerified)
            {
                return ResponseHelpers.GenerateFailedResult(ErrorType.BadRequest, UserErrorMessages.UserAlreadyVerified);
            }
            UserAccountLoginData.IsVerified = true;
            await _UserAccountLoginRepository.UpdateAsync(UserAccountLoginData, true);
            return Result.Success;

        }
    }
}
