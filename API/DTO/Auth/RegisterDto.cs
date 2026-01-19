namespace DTO.Auth
{
    public class RegisterDto : EmailPasswordDto
    {
        public string Username { get; set; } = string.Empty;
    }
}
