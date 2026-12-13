namespace Hotel.Services.Dtos.Account
{
    public class UserResponseDto
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Role { get; set; }
        public string Token { get; set; } = null!;
    }
}
