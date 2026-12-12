using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TravelBooker.Api.Authorization.Policies.Attributes;
using TravelBooker.Api.Common.Controllers;
using TravelBooker.Api.Common.Models;
using TravelBooker.Api.User.Constants;
using TravelBooker.Application.App.Constants;
using TravelBooker.Application.User.Constants;
using TravelBooker.Application.User.Contracts.Services;
using TravelBooker.Application.User.Dto;

namespace TravelBooker.Api.User.Controllers
{
    [EnableRateLimiting("SensitiveEndpoint")]
    [Route("user-account")]
    public class UserAuthenticationController : BaseController
    {
        private readonly IUserAuthenticationService _userAuthenticationService;
        private readonly IValidator<UserAccountLoginDto> _userAccountLoginValidator;
        private readonly IValidator<UserAccountRegisterDto> _userAccountRegistrationValidator;
        private readonly IUserAccountRolePermissionSectionCacheService _cacheService;

        public UserAuthenticationController(
            IUserAuthenticationService userAuthenticationService,
            IUserAccountRolePermissionSectionCacheService cacheService,
            IValidator<UserAccountLoginDto> userAccountLoginValidator,
            IValidator<UserAccountRegisterDto> userAccountRegistrationValidator)
        {
            _userAuthenticationService = userAuthenticationService;
            _userAccountLoginValidator = userAccountLoginValidator;
            _userAccountRegistrationValidator = userAccountRegistrationValidator;
            _cacheService = cacheService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUserAsync(UserAccountLoginDto loginRequest)
        {
            var validationResult = _userAccountLoginValidator.Validate(loginRequest);
            if (!validationResult.IsValid)
            {
                return ProcessInvalidPayload(validationResult);
            }
            var userLoginDataResult = await _userAuthenticationService.TryGetUserFromCredentialsAsync(loginRequest);
            if (!userLoginDataResult.IsSuccess)
            {
                return ProcessError(userLoginDataResult.Error);
            }
            var jwt = _userAuthenticationService.CreateToken(userLoginDataResult.Value!);

            return Ok(new
            {
                Token = jwt
            });
        }
        [PermissionAuthorization(AppSectionAbrvs.UserAccount, PermissionOperator.And, [UserAccountPermissionAbrvs.Read])]
        [HttpGet("test")]
        public async Task<IActionResult> TestMethod()
        {
            throw new ArgumentException("TEST");
            return Ok("Works");
        }

        [HttpPost("resend-verification")]
        public async Task<IActionResult> ResendVerificationLinkAsync(UserAccountEmailPayload userRequest)
        {
            await _userAuthenticationService.InvalidateAndResendVerificationTokenAsync(userRequest.Email);
            return Ok(ResponseMessages.VerificationLinkResent);
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUserAsync(UserAccountRegisterDto registerRequest)
        {
            var validationResult = _userAccountRegistrationValidator.Validate(registerRequest);
            if (!validationResult.IsValid)
            {
                return ProcessInvalidPayload(validationResult);
            }
            var result = await _userAuthenticationService.RegisterUser(registerRequest);
            return result.Resolve(() => Created(), ProcessError);
        }

        [HttpGet("verify-confirmation/{verificationToken}")]
        public async Task<IActionResult> VerifyUserAsync(string verificationToken, CancellationToken cancellationToken)
        {
            var result = await _userAuthenticationService.VerifyUserAccountFromConfirmationToken(verificationToken, cancellationToken);
            return result.Resolve(() => Ok(), ProcessError);
        }
    }
}
