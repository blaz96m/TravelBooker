using Microsoft.AspNetCore.DataProtection;
using System.Security.Cryptography;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Extensions;

namespace TravelBooker.Infrastructure.Common.Factories
{
    public class DataEncryptionService : IDataEncryptionService
    {
        private readonly IDataProtectionProvider _dataProtector;
        private const string tokenDetailsSeparator = "|";
        public DataEncryptionService(IDataProtectionProvider dataProtector)
        {
            _dataProtector = dataProtector;
        }

        private string GenerateTokenPayload(string[] tokenDetails) => string.Join(tokenDetailsSeparator, tokenDetails);

        private string[] DestructurePayloadFromToken(string token) => token.Split(tokenDetailsSeparator);

        private string CreateEncryptionKey(string identifier, string[] tokenDetails)
        {
            var protector = _dataProtector.CreateProtector(identifier);
            return protector.Protect(GenerateTokenPayload(tokenDetails));
        }

        private string CreateTimeLimitedEncryptionKey(string identifier, string[] tokenDetails, TimeSpan expiresAfter)
        {
            var protector = _dataProtector.CreateProtector(identifier).ToTimeLimitedDataProtector();
            return protector.Protect(GenerateTokenPayload(tokenDetails), expiresAfter);
        }

        public string[]? DecryptToken(string identifier, string token, bool isTimeLimited = false)
        {
            try
            {
                if (isTimeLimited)
                {
                    var protector = _dataProtector.CreateProtector(identifier).ToTimeLimitedDataProtector();
                    return DestructurePayloadFromToken(protector.Unprotect(token));
                }
                else
                {
                    var protector = _dataProtector.CreateProtector(identifier);
                    return DestructurePayloadFromToken(protector.Unprotect(token));
                }
            }
            catch (CryptographicException)
            {
                return null;
            }
        }


        public string CreateEncryptedToken(string sectionIdentifier, string primaryKey, string[]? additionalTokenPayload = null, DateTime? dateExpired = null)
        {
            string[] tokenPayload = [primaryKey];
            if (additionalTokenPayload != null && !additionalTokenPayload.IsEmpty())
            {
                tokenPayload = [.. tokenPayload, .. additionalTokenPayload];
            }
            if (dateExpired != null)
            {
                var nowUtc = DateTime.UtcNow;
                var tokenDuration = dateExpired.Value.Subtract(nowUtc);
                return CreateTimeLimitedEncryptionKey(sectionIdentifier, tokenPayload, tokenDuration);
            }
            return CreateEncryptionKey(sectionIdentifier, tokenPayload);
        }
    }
}
