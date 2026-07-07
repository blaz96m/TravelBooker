using FluentValidation;
using TravelBooker.Application.Common.Constants;
using TravelBooker.Application.User.Dto;

namespace TravelBooker.Application.User.Validation
{
    public class UserAccountLoginValidator : AbstractValidator<UserAccountLoginDto>
    {
        public UserAccountLoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage(ErrorMessages.FieldRequired("Email"))
                .EmailAddress()
                .WithMessage(ErrorMessages.InvalidEmailProvided)
                .MaximumLength(320)
                .WithMessage(ErrorMessages.EmailTooLong);

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage(ErrorMessages.FieldRequired("Password"));
        }
    }
}

