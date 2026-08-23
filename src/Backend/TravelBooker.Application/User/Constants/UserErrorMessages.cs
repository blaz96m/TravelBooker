namespace TravelBooker.Application.User.Constants
{
    public static class UserErrorMessages
    {
        public const string UserEmailAlreadyExists = "A user with the same email address already exists.";

        public const string UserAlreadyVerified = "User is already veified";

        public const string TokenExpired = "User token expired";


        public const string UserRegistrationVerificationTokenExpired = "The verification token has expired!";

        public const string PasswordToShort = "Password must be at least 6 characters long";

        public const string PasswordNumericSymbolMissing = "Password must contain at least one numeric symbol";

        public const string PasswordUpercaseCharMissing = "Password must contain at least one uppercase character!";

        public const string ExpiredTokenStillPresent = "Expired token still present in the database!";

        public const string InvalidLoginCredentials = "Invalid login credentials!";

        public const string UnverifiedUserLoginAttempt = "Your email address has not been verified. Please verify your account before signing in.";

        public const string InvalidRoleDuringRegistration = "The provided user account role id is not supported!";


        public static string TokenEntryNotFound(string userId, string tokenType) => $"Token of type: {tokenType} was not found for user id: {userId}";

        public static string PasswordMissingSpecialChar(string specialCharacters) => $"Password must contain at least one special character: '{specialCharacters}'";
    }
}
