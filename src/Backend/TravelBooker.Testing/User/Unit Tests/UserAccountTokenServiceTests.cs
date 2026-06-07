using NSubstitute;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Request;
using TravelBooker.Application.Common.Enums;
using TravelBooker.Application.User.Constants;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Dto;
using TravelBooker.Application.User.Filters;
using TravelBooker.Application.User.Services;
using TravelBooker.Domain.User;

namespace TravelBooker.Testing.User.Unit_Tests;

public class UserAccountTokenServiceTests
{
    private readonly IUserAccountTokenRepository _repository;
    private readonly IDataEncryptionService _encryptionService;
    private readonly UserAccountTokenService _sut;

    private const string GeneratedToken = "generated_token_123";
    private const long UserId = 42L;

    public UserAccountTokenServiceTests()
    {
        _repository = Substitute.For<IUserAccountTokenRepository>();
        _encryptionService = Substitute.For<IDataEncryptionService>();
        _sut = new UserAccountTokenService(_repository, _encryptionService);
    }

    private static UserAccountTokenCreateDto DefaultDto(DateTime? expiryDate = null) => new()
    {
        TokenSectionName = TokenIdentifiers.EmailVerification,
        UserAccountLoginId = UserId,
        TokenType = UserAccountTokenType.EmailVerification,
        ExpiryDate = expiryDate ?? DateTime.UtcNow.AddDays(1)
    };

    private static UserAccountToken ExistingToken(string token = "old_token", DateTime? expiryDate = null) => new()
    {
        Id = 1,
        UserAccountLoginId = UserId,
        TokenType = UserAccountTokenType.EmailVerification,
        Token = token,
        ExpiryDate = expiryDate ?? DateTime.UtcNow.AddDays(1)
    };

    private void SetupFindToken(UserAccountToken? token)
    {
        IEnumerable<UserAccountToken> results = token is null
            ? []
            : [token];
        _repository.FindTokenEntryAsync(Arg.Any<IRequestModel<UserAccountTokenFilter>>())
            .Returns(results);
    }

    // CreateOrUpdateUserTokenAsync

    [Fact]
    public async Task CreateOrUpdateUserToken_WhenNoExistingEntry_CallsCreateAndSave()
    {
        _encryptionService.CreateEncryptedToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string[]?>(), Arg.Any<DateTime?>())
            .Returns(GeneratedToken);
        SetupFindToken(null);

        await _sut.CreateOrUpdateUserTokenAsync(DefaultDto());

        await _repository.Received(1).CreateAndSaveAsync(Arg.Any<UserAccountToken>());
        await _repository.DidNotReceive().UpdateAndSaveAsync(Arg.Any<UserAccountToken>());
    }

    [Fact]
    public async Task CreateOrUpdateUserToken_WhenEntryExists_CallsUpdateAndSave()
    {
        _encryptionService.CreateEncryptedToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string[]?>(), Arg.Any<DateTime?>())
            .Returns(GeneratedToken);
        SetupFindToken(ExistingToken());

        await _sut.CreateOrUpdateUserTokenAsync(DefaultDto());

        await _repository.Received(1).UpdateAndSaveAsync(Arg.Any<UserAccountToken>());
        await _repository.DidNotReceive().CreateAndSaveAsync(Arg.Any<UserAccountToken>());
    }

    [Fact]
    public async Task CreateOrUpdateUserToken_WhenEntryExists_UpdatesTokenValue()
    {
        _encryptionService.CreateEncryptedToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string[]?>(), Arg.Any<DateTime?>())
            .Returns(GeneratedToken);
        var existing = ExistingToken("old_token");
        SetupFindToken(existing);

        await _sut.CreateOrUpdateUserTokenAsync(DefaultDto());

        Assert.Equal(GeneratedToken, existing.Token);
    }

    [Fact]
    public async Task CreateOrUpdateUserToken_ReturnsGeneratedToken()
    {
        _encryptionService.CreateEncryptedToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string[]?>(), Arg.Any<DateTime?>())
            .Returns(GeneratedToken);
        SetupFindToken(null);

        var result = await _sut.CreateOrUpdateUserTokenAsync(DefaultDto());

        Assert.Equal(GeneratedToken, result);
    }

    // ResolveUserTokenAsync

    [Fact]
    public async Task ResolveUserToken_WhenDecryptionFails_ReturnsNotFound()
    {
        _encryptionService.DecryptToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns((string[]?)null);

        var result = await _sut.ResolveUserTokenAsync("bad_token", UserAccountTokenType.EmailVerification, TokenIdentifiers.EmailVerification);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        await _repository.DidNotReceive().FindTokenEntryAsync(Arg.Any<IRequestModel<UserAccountTokenFilter>>());
    }

    [Fact]
    public async Task ResolveUserToken_WhenTokenEntryMissingFromDb_ReturnsInternalError()
    {
        _encryptionService.DecryptToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns([UserId.ToString()]);
        SetupFindToken(null);

        var result = await _sut.ResolveUserTokenAsync("token", UserAccountTokenType.EmailVerification, TokenIdentifiers.EmailVerification);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.InternalError, result.Error.Type);
    }

    [Fact]
    public async Task ResolveUserToken_WhenTokenMismatch_ReturnsNotFoundWithNoCleanup()
    {
        _encryptionService.DecryptToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns([UserId.ToString()]);
        SetupFindToken(ExistingToken("different_token"));

        var result = await _sut.ResolveUserTokenAsync("token", UserAccountTokenType.EmailVerification, TokenIdentifiers.EmailVerification);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        await _repository.DidNotReceive().UpdateAndSaveAsync(Arg.Any<UserAccountToken>());
    }

    [Fact]
    public async Task ResolveUserToken_WhenExpiredButPresent_CleansUpAndReturnsNotFound()
    {
        const string token = "the_token";
        _encryptionService.DecryptToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns([UserId.ToString()]);
        SetupFindToken(ExistingToken(token, expiryDate: DateTime.UtcNow.AddDays(-1)));

        var result = await _sut.ResolveUserTokenAsync(token, UserAccountTokenType.EmailVerification, TokenIdentifiers.EmailVerification);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        await _repository.Received(1).UpdateAndSaveAsync(
            Arg.Is<UserAccountToken>(t => t.Token == "" && t.ExpiryDate == null));
    }

    [Fact]
    public async Task ResolveUserToken_WhenValid_ExpiresTokenAndReturnsUserDetails()
    {
        const string token = "valid_token";
        var userDetails = new[] { UserId.ToString() };
        _encryptionService.DecryptToken(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>()).Returns(userDetails);
        SetupFindToken(ExistingToken(token, expiryDate: DateTime.UtcNow.AddDays(1)));

        var result = await _sut.ResolveUserTokenAsync(token, UserAccountTokenType.EmailVerification, TokenIdentifiers.EmailVerification);

        Assert.True(result.IsSuccess);
        Assert.Equal(userDetails, result.Value);
        await _repository.Received(1).UpdateAndSaveAsync(
            Arg.Is<UserAccountToken>(t => t.Token == "" && t.ExpiryDate == null));
    }
}
