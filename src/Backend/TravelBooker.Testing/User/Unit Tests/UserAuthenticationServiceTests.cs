using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using NSubstitute;
using TravelBooker.Application.Common.Config;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Request;
using TravelBooker.Application.Common.Enums;
using TravelBooker.Application.Common.Models.Response;
using TravelBooker.Application.User.Contracts.Facades;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Dto;
using TravelBooker.Application.User.Services;
using TravelBooker.Domain;

namespace TravelBooker.Testing.User.Services;

public class UserAuthenticationServiceTests
{
    private readonly IUserAccountLoginRepository _repository;
    private readonly IPasswordHasher<UserAccountLogin> _passwordHasher;
    private readonly ILoggerService _loggerService;
    private readonly IUserAuthenticationServiceFacade _facade;
    private readonly IDbContextTransaction _transaction;
    private readonly UserAuthenticationService _sut;

    private const string GeneratedToken = "token123";
    private const string HashedPassword = "hashed";

    private static UserAccountRegisterDto DefaultDto() => new() { Email = "fresh@example.com", Password = "Password1!" };
    private static UserAccountLogin DefaultDomainModel() => new() { Id = 1, Email = "fresh@example.com", Password = HashedPassword };

    public UserAuthenticationServiceTests()
    {
        _repository = Substitute.For<IUserAccountLoginRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher<UserAccountLogin>>();
        _loggerService = Substitute.For<ILoggerService>();
        _facade = Substitute.For<IUserAuthenticationServiceFacade>();
        _transaction = Substitute.For<IDbContextTransaction>();

        _repository.BeginTransactionAsync().Returns(_transaction);

        var jwtConfig = Options.Create(new JwtConfig
        {
            PrivateKey = "test-key-that-is-long-enough-for-hmac",
            ValidIssuer = "test-issuer",
            ValidAudience = "test-audience",
            Duration = "10"
        });

        _sut = new UserAuthenticationService(_repository, _passwordHasher, _loggerService, _facade, jwtConfig);
    }

    private void ConfigureRegisterSuccess(UserAccountRegisterDto dto, UserAccountLogin createdUser)
    {
        _repository.UserAccountLoginDataExistsAsync(dto.Email).Returns(false);
        _passwordHasher.HashPassword(Arg.Any<UserAccountLogin>(), Arg.Any<string>()).Returns(HashedPassword);
        _repository.CreateAndSaveAsync(Arg.Any<UserAccountLogin>()).Returns(createdUser);
        _facade.CreateOrUpdateAccountVerificationTokenAsync(createdUser.Id).Returns(GeneratedToken);
        _facade.SendAccountVerificationEmailAsync(Arg.Any<string>(), Arg.Any<string>()).Returns(Result.Success);
    }

    [Fact]
    public async Task RegisterUser_WhenEmailAlreadyExists_ReturnsConflictResult()
    {
        var dto = new UserAccountRegisterDto { Email = "existing@example.com", Password = "Password1!" };
        _repository.UserAccountLoginDataExistsAsync(dto.Email).Returns(true);

        var result = await _sut.RegisterUser(dto);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        await _repository.DidNotReceive().CreateAndSaveAsync(Arg.Any<UserAccountLogin>());
    }

    [Fact]
    public async Task RegisterUser_HashesCorrectPassword()
    {
        var dto = DefaultDto();
        var createdUser = DefaultDomainModel();
        ConfigureRegisterSuccess(dto, createdUser);

        await _sut.RegisterUser(dto);

        _passwordHasher.Received(1).HashPassword(Arg.Any<UserAccountLogin>(), Arg.Is<string>(p => p == dto.Password));
    }

    [Fact]
    public async Task RegisterUser_CreatesVerificationTokenViaFacade()
    {
        var dto = DefaultDto();
        var createdUser = DefaultDomainModel();
        ConfigureRegisterSuccess(dto, createdUser);

        await _sut.RegisterUser(dto);

        await _facade.Received(1).CreateOrUpdateAccountVerificationTokenAsync(createdUser.Id);
    }

    [Fact]
    public async Task RegisterUser_SendsVerificationEmailViaFacade()
    {
        var dto = DefaultDto();
        var createdUser = DefaultDomainModel();
        ConfigureRegisterSuccess(dto, createdUser);

        await _sut.RegisterUser(dto);

        await _facade.Received(1).SendAccountVerificationEmailAsync(createdUser.Email, GeneratedToken);
    }

    [Fact]
    public async Task RegisterUser_ReturnsSuccess()
    {
        var dto = DefaultDto();
        var createdUser = DefaultDomainModel();
        ConfigureRegisterSuccess(dto, createdUser);

        var result = await _sut.RegisterUser(dto);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task RegisterUser_WhenEmailSendFails_StillReturnsSuccessAndLogsError()
    {
        var dto = DefaultDto();
        var createdUser = DefaultDomainModel();
        _repository.UserAccountLoginDataExistsAsync(dto.Email).Returns(false);
        _passwordHasher.HashPassword(Arg.Any<UserAccountLogin>(), Arg.Any<string>()).Returns(HashedPassword);
        _repository.CreateAndSaveAsync(Arg.Any<UserAccountLogin>()).Returns(createdUser);
        _facade.CreateOrUpdateAccountVerificationTokenAsync(Arg.Any<long>()).Returns(GeneratedToken);
        _facade.SendAccountVerificationEmailAsync(Arg.Any<string>(), Arg.Any<string>())
            .Returns(Result.Failure(Error.InternalError("SMTP unavailable")));

        var result = await _sut.RegisterUser(dto);

        Assert.True(result.IsSuccess);
        _loggerService.Received(1).LogError(Arg.Any<string>());
    }

    [Fact]
    public async Task VerifyUser_WhenFacadeReturnsFailure_ReturnsFailureWithoutFetchingUser()
    {
        var token = "invalid_token";
        _facade.ResolveAccountVerificationTokenAsync(token)
            .Returns(Result<string[]>.Failure(Error.NotFound("Token expired")));

        var result = await _sut.VerifyUserAccountFromConfirmationToken(token);

        Assert.False(result.IsSuccess);
        await _repository.DidNotReceive().GetSingleAsync(Arg.Any<long>(), Arg.Any<IRequestModel>());
    }

    [Fact]
    public async Task VerifyUser_WhenValidToken_SetsIsVerifiedAndReturnsSuccess()
    {
        var token = "valid_token";
        var user = new UserAccountLogin { Id = 5, Email = "test@example.com", IsVerified = false, Password = "pw123" };
        _facade.ResolveAccountVerificationTokenAsync(token).Returns(Result<string[]>.Success(["5"]));
        _repository.GetSingleAsync(5L, Arg.Any<IRequestModel>()).Returns(user);

        var result = await _sut.VerifyUserAccountFromConfirmationToken(token);

        Assert.True(result.IsSuccess);
        Assert.True(user.IsVerified);
        _repository.Received(1).Update(Arg.Any<UserAccountLogin>());
        await _repository.Received(1).SaveAsync();
    }
}
