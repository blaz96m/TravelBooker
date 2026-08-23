using TravelBooker.Application.User.Dto;
using TravelBooker.Application.User.Validation;

namespace TravelBooker.Testing.User.Validation;

public class UserAccountRegisterDtoValidatorTests
{
    private readonly UserAccountRegistrationValidator _validator = new();

    [Fact]
    public void Validate_WithValidEmailAndPassword_Passes()
    {
        var dto = new UserAccountRegisterDto { Email = "user@example.com", Password = "Password1!", UserAccountRoleId = 2 };

        var result = _validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("@nodomain.com")]
    public void Validate_WithInvalidEmail_FailsOnEmailProperty(string email)
    {
        var dto = new UserAccountRegisterDto { Email = email, Password = "Password1!", UserAccountRoleId = 2 };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UserAccountRegisterDto.Email));
    }

    [Fact]
    public void Validate_WithNoRoleId_Fails()
    {
        var dto = new UserAccountRegisterDto { Email = "user@example.com", Password = "Password1!" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UserAccountRegisterDto.UserAccountRoleId));
    }

    [Fact]
    public void Validate_WithEmptyPassword_FailsOnPasswordProperty()
    {
        var dto = new UserAccountRegisterDto { Email = "user@example.com", UserAccountRoleId = 2, Password = "" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UserAccountRegisterDto.Password));
    }

    [Fact]
    public void Validate_WithPasswordTooShort_Fails()
    {
        var dto = new UserAccountRegisterDto { Email = "user@example.com", UserAccountRoleId = 2, Password = "Ab1!" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UserAccountRegisterDto.Password));
    }

    [Fact]
    public void Validate_WithPasswordMissingUppercase_Fails()
    {
        var dto = new UserAccountRegisterDto { Email = "user@example.com", UserAccountRoleId = 2, Password = "password1!" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UserAccountRegisterDto.Password));
    }

    [Fact]
    public void Validate_WithPasswordMissingDigit_Fails()
    {
        var dto = new UserAccountRegisterDto { Email = "user@example.com", UserAccountRoleId = 2, Password = "Password!" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UserAccountRegisterDto.Password));
    }

    [Fact]
    public void Validate_WithPasswordMissingSpecialChar_Fails()
    {
        var dto = new UserAccountRegisterDto { Email = "user@example.com", UserAccountRoleId = 2, Password = "Password1" };

        var result = _validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UserAccountRegisterDto.Password));
    }

    [Theory]
    [InlineData("!", true)]
    [InlineData("@", true)]
    [InlineData("#abc", true)]
    [InlineData("abc", false)]
    [InlineData("abc123", false)]
    public void SpecialCharacterExists_ReturnsExpectedResult(string input, bool expected)
    {
        var result = UserAccountRegistrationValidator.SpecialCharacterExists(input);

        Assert.Equal(expected, result);
    }
}
