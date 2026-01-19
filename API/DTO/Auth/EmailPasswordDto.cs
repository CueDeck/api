namespace DTO.Auth
{
    public class EmailPasswordDto : EmailDto
    {
        public string Password { get; set; } = string.Empty;
    }
}
