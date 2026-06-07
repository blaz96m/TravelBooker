namespace TravelBooker.Application.Common.Contracts.Persistence
{
    public interface IDataEncryptionService
    {
        string CreateEncryptedToken(string sectionIdentifier, string primaryKey, string[]? additionalTokenPayload = null, DateTime? dateExpired = null);

        string[]? DecryptToken(string identifier, string token, bool isTimeLimited = false);
    }
}
