using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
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
using TravelBooker.Application.User.Filters;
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

        public readonly List<string> _defaultAllowedUserRolesOnRegister = [UserAccountRoleAbrvs.Lister, UserAccountRoleAbrvs.Renter];

        public async Task<Result<UserAccountLogin>> TryGetUserFromCredentialsAsync(UserAccountLoginDto loginCredentials)
        {
            var userLoginFilter = new UserAccountLoginFilter
            {
                Emails = [loginCredentials.Email]
            };

            var requestOptions = new RequestModel<UserAccountLoginFilter>
            {
                Filter = userLoginFilter,
                Embeds = [UserAccountLoginEmbedKeys.LoginRolesWithRole]
            };

            var userLoginData = (await userAccountLoginRepository.FindUserAccountLoginDataAsync(requestOptions)).FirstOrDefault();

            if (userLoginData is null || !IsValidPassword(userLoginData, loginCredentials.Password))
            {
                return ResponseHelpers.GenerateFailedResult<UserAccountLogin>(ErrorType.Unauthorized, UserErrorMessages.InvalidLoginCredentials);
            }

            if (!userLoginData.IsVerified)
            {
                return ResponseHelpers.GenerateFailedResult<UserAccountLogin>(ErrorType.Forbidden, UserErrorMessages.UnverifiedUserLoginAttempt);
            }

            return Result<UserAccountLogin>.Success(userLoginData);

        }

        private bool IsValidPassword(UserAccountLogin userAccountLoginData, string providedPassword)
        {
            PasswordVerificationResult result = passwordHasher.VerifyHashedPassword(userAccountLoginData, userAccountLoginData.Password, providedPassword);
            return result == PasswordVerificationResult.Success;
        }

        private SigningCredentials GetSigningCredentials()
        {
            var key = Encoding.UTF8.GetBytes(jwtConfig.Value.PrivateKey);
            var secret = new SymmetricSecurityKey(key);

            return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
        }

        public string CreateToken(UserAccountLogin userAccountLoginData)
        {
            var signingCredentials = GetSigningCredentials();
            var claims = GetTokenClaims(userAccountLoginData);
            var tokenOptions = GenerateTokenOptions(signingCredentials, claims);

            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }


        private List<Claim> GetTokenClaims(UserAccountLogin userAccountLoginData)
        {
            List<Claim> claims = [
                new Claim(type: JwtClaimTypes.AccountLoginId, value: userAccountLoginData.Id.ToString())
            ];
            var userRoles = userAccountLoginData.UserAccountLoginRoles;

            List<string> rolesIdsToAddToClaim = [];
            if (userRoles is not null)
            {
                foreach (var role in userRoles)
                {
                    rolesIdsToAddToClaim.Add(role.UserAccountRoleId.ToString());
                }
            }
            if (rolesIdsToAddToClaim.Any())
            {
                claims.Add(new Claim(JwtClaimTypes.AccountRoleIds, string.Join(",", rolesIdsToAddToClaim)));
            }
            return claims;
        }

        private async Task<Result> ValidateUserAccountRegistrationPayloadAsync(UserAccountRegisterDto registrationDto, bool isAdmin = false, CancellationToken cancellationToken = default)
        {
            var allowedUserRoleNames = _defaultAllowedUserRolesOnRegister.ToList();
            if (isAdmin)
            {
                allowedUserRoleNames.Add(UserAccountRoleAbrvs.Administrator);
            }
            var isRoleAllowed = await serviceFacade.IsUserRoleIdValidForRegistration(registrationDto.UserAccountRoleId, allowedUserRoleNames, cancellationToken);
            if (!isRoleAllowed)
            {
                return ResponseHelpers.GenerateFailedResult(ErrorType.BadRequest, UserErrorMessages.InvalidRoleDuringRegistration);
            }

            var userEmailExists = await userAccountLoginRepository.UserAccountLoginDataExistsAsync(registrationDto.Email);
            if (userEmailExists)
            {
                return ResponseHelpers.GenerateFailedResult(ErrorType.Conflict, UserErrorMessages.UserEmailAlreadyExists);
            }

            return Result.Success;
        }

        private string GenerateRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

        private JwtSecurityToken GenerateTokenOptions(SigningCredentials signingCredentials, List<Claim> claims)
        {
            var jwtSettings = jwtConfig.Value;

            return new JwtSecurityToken
            (
                signingCredentials: signingCredentials,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings.Duration)),
                issuer: jwtSettings.ValidIssuer,
                audience: jwtSettings.ValidAudience
            );

        }

        public async Task InvalidateAndResendVerificationTokenAsync(string userEmail, CancellationToken cancellationToken = default)
        {
            var userLoginFilter = new UserAccountLoginFilter
            {
                Emails = [userEmail]
            };
            var requestOptions = new RequestModel<UserAccountLoginFilter>
            {
                Filter = userLoginFilter,
            };

            var userResponse = (await userAccountLoginRepository.FindUserAccountLoginDataAsync(requestOptions, cancellationToken)).FirstOrDefault();
            if (userResponse != null && !userResponse.IsVerified)
            {
                var verificationToken = await serviceFacade.CreateOrUpdateAccountVerificationTokenAsync
                (
                    userResponse.Id
                );
                var emailResult = await serviceFacade.SendAccountVerificationEmailAsync(userResponse.Email, verificationToken);

                if (!emailResult.IsSuccess)
                {
                    loggerService.LogError($"Failed to send verification link for created user with id: {userResponse.Id}");
                }
            }
        }


        public async Task<Result> RegisterUser(UserAccountRegisterDto registerDto, bool isAdministrator = false, CancellationToken cancellationToken = default)
        {
            var validationResult = await ValidateUserAccountRegistrationPayloadAsync(registerDto, isAdministrator, cancellationToken);
            if (!validationResult.IsSuccess)
            {
                var error = validationResult.Error;
                return ResponseHelpers.GenerateFailedResult(error.Type, error.Message);
            }

            var domainModel = UserAccountLoginDomainMapper.ToDomain(registerDto);

            var hashedPassword = passwordHasher.HashPassword(domainModel, domainModel.Password);
            domainModel.Password = hashedPassword;

            UserAccountLogin? createdUser;
            string? verificationToken;
            var userRoleId = registerDto.UserAccountRoleId;

            await using var transaction = await userAccountLoginRepository.BeginTransactionAsync();
            try
            {
                createdUser = await userAccountLoginRepository.CreateUserAccountLoginAsync(domainModel, userRoleId, cancellationToken);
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

        public async Task<Result> VerifyUserAccountFromConfirmationToken(string token, CancellationToken cancellationToken = default)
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
                var updateRes = await userAccountLoginRepository.VerifyUserAsync(userId, cancellationToken);
                if (updateRes <= 0)
                {
                    var message = $"User profile not found for specified verification token. User Profile Id: {userId}";
                    loggerService.LogError(message);
                    throw new Exception(message);
                }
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
