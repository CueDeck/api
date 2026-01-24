namespace Entities
{
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string Token { get; set; } = Guid.NewGuid().ToString();
        public long UserId { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool Revoked { get; set; }
    }

}
