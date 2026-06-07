namespace TravelBooker.Application.Common.Utils
{
    public static class TokenHelpers
    {
        public static long ParseUserIdFromDecryptedToken(string[] userDetails)
        {
            var userIdParam = userDetails[0];
            var isUserIdParsed = long.TryParse(userIdParam, out long parsedUserId);
            if (!isUserIdParsed)
            {
                throw new Exception($"Invalid verification token configuration. Could not parse user id {userIdParam}");
            }
            return parsedUserId;

        }
    }
}
