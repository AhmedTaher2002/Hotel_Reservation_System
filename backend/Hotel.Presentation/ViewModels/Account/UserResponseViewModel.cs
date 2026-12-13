namespace Hotel.Presentation.ViewModels.Account
{
    public class UserResponseViewModel
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Role { get; set; }
        public string Token { get; set; } = null!;
    }
}
