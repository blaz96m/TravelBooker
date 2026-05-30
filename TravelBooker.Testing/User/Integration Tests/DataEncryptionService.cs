using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Infrastructure.Common.Factories;

namespace TravelBooker.Testing.User.Integration_Tests;

public class DataEncryptionServiceTests
{
    private readonly IDataEncryptionService _sut;
    private const string Section = "test-section";

    public DataEncryptionServiceTests()
    {
        var provider = new ServiceCollection()
            .AddDataProtection()
            .Services
            .BuildServiceProvider()
            .GetRequiredService<IDataProtectionProvider>();

        _sut = new DataEncryptionService(provider);
    }

    [Fact]
    public void CreateEncryptedToken_WithPrimaryKeyOnly_RoundTripsSuccessfully()
    {
        var token = _sut.CreateEncryptedToken(Section, "42", []);
        var result = _sut.DecryptToken(Section, token);

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("42", result[0]);
    }

    [Fact]
    public void CreateEncryptedToken_WithAdditionalPayload_AllValuesRoundTrip()
    {
        var token = _sut.CreateEncryptedToken(Section, "42", ["extra1", "extra2"]);
        var result = _sut.DecryptToken(Section, token);

        Assert.NotNull(result);
        Assert.Equal(3, result.Length);
        Assert.Equal("42", result[0]);
        Assert.Equal("extra1", result[1]);
        Assert.Equal("extra2", result[2]);
    }

    [Fact]
    public void CreateEncryptedToken_WithFutureExpiry_RoundTripsSuccessfully()
    {
        var token = _sut.CreateEncryptedToken(Section, "42", [], DateTime.UtcNow.AddDays(1));
        var result = _sut.DecryptToken(Section, token, isTimeLimited: true);

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("42", result[0]);
    }

    [Fact]
    public void DecryptToken_WithWrongSection_ReturnsNull()
    {
        var token = _sut.CreateEncryptedToken(Section, "42", []);
        var result = _sut.DecryptToken("wrong-section", token);

        Assert.Null(result);
    }

    [Fact]
    public void DecryptToken_WithInvalidToken_ReturnsNull()
    {
        var result = _sut.DecryptToken(Section, "not_a_real_token");

        Assert.Null(result);
    }
}
