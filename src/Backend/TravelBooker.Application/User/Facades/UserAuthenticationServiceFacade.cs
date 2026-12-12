using Microsoft.Extensions.Options;
using TravelBooker.Application.Common.Config;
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
        IUserAccountRoleCacheService userAccountRoleCacheService,
        IEmailService emailService,
        IOptions<AppConfig> appConfig
    ) : IUserAuthenticationServiceFacade
    {

        private const string FrontendVerificationUrl = "verify-account";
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
            var baseFrontendLink = appConfig.Value.FrontendUrl;
            var verificationLink = $"{baseFrontendLink}/{FrontendVerificationUrl}/verify-confirmation?verificationToken={verificationToken}";
            var emailToSend = new EmailDetails
            {
                Subject = "Account Verification",
                HtmlBody = $"Please verify your account by clicking on the following link: <a href=\"{verificationLink}\">{verificationLink}</a>",
                ToEmail = accountEmail
            };
            return await emailService.SendEmailAsync(emailToSend);
        }

        public async Task<bool> IsUserRoleIdValidForRegistration(long userAccountRoleId, List<string> rolesAllowedForRegularRegistration, CancellationToken cancellationToken = default)
        {
            var userAccountRole = await userAccountRoleCacheService.GetByIdAsync(userAccountRoleId, cancellationToken: cancellationToken);
            if (userAccountRole != null)
            {
                return rolesAllowedForRegularRegistration.Contains(userAccountRole.Abrv);
            }
            return false;
        }
    }
}
