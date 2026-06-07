namespace TravelBooker.Application.Common.Config
{
    public class JwtConfig
    {
        public required string PrivateKey { get; set; }

        public required string ValidIssuer { get; set; }

        public required string ValidAudience { get; set; }

        public required string Duration { get; set; }
    }
}
