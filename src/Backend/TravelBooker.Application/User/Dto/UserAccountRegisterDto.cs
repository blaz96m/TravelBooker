namespace TravelBooker.Application.User.Dto
{
    public record UserAccountRegisterDto
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public long UserAccountRoleId { get; set; }
    }
}
