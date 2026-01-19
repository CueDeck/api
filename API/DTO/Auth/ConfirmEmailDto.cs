namespace DTO.Auth
{
    public class ConfirmEmailDto
    {
        public long UserId { get; set; }
        public string Token { get; set; } = string.Empty;
    }
}
