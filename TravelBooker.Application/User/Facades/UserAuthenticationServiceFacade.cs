using TravelBooker.Application.Common.Contracts.Services;
using TravelBooker.Application.Common.Models;
using TravelBooker.Application.Common.Models.Response;
using TravelBooker.Application.User.Constants;
using TravelBooker.Application.User.Contracts.Facades;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Application.User.Dto;
using TravelBooker.Domain.User;

namespace TravelBooker.Application.User.Facades
{
    public class UserAuthenticationServiceFacade(
        IUserAccountTokenService userAccountTokenService,
        IEmailService emailService
    ) : IUserAuthenticationServiceFacade
    {
        public async Task<string> CreateOrUpdateAccountVerificationTokenAsync(long userAccountLoginId)
        {
            var tokenExpirationDate = DateTime.UtcNow.AddDays(1);
            var userAccountTokenDto = new UserAccountTokenCreateDto
            {
                TokenSectionName = TokenIdentifiers.EmailVerification,
                UserAccountLoginId = userAccountLoginId,
                TokenType = UserAccountTokenType.EmailVerification,
                ExpiryDate = tokenExpirationDate
            };
            return await userAccountTokenService.CreateOrUpdateUserTokenAsync(userAccountTokenDto);
        }

        public async Task<Result<string[]>> ResolveAccountVerificationTokenAsync(string token)
            => await userAccountTokenService.ResolveUserTokenAsync(token, UserAccountTokenType.EmailVerification, TokenIdentifiers.EmailVerification);

        public async Task<Result> SendAccountVerificationEmailAsync(string accountEmail, string verificationToken)
        {
            // ONLY A TEMPORARY LINK
            var verificationLink = $"http://localhost:8080/api/user-account/verify-confirmation?verificationToken={verificationToken}";
            var emailToSend = new EmailDetails
            {
                Subject = "Account Verification",
                HtmlBody = $"Please verify your account by clicking on the following link: {verificationLink}",
                ToEmail = accountEmail
            };
            return await emailService.SendEmailAsync(emailToSend);
        }
    }
}
