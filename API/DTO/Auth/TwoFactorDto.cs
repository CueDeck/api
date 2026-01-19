namespace DTO.Auth
{
    public class TwoFactorDto
    {
        public string Code { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
