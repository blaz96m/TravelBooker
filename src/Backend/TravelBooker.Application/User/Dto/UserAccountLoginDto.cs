namespace TravelBooker.Application.User.Dto
{
    public record UserAccountLoginDto
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
