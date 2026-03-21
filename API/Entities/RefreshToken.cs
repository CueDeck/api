using System.Diagnostics.CodeAnalysis;

namespace Entities
{
    public class RefreshToken
    {
        [ExcludeFromCodeCoverage]
        public Guid Id { get; set; }

        [ExcludeFromCodeCoverage]
        public string Token { get; set; } = Guid.NewGuid().ToString();

        [ExcludeFromCodeCoverage]
        public long UserId { get; set; }

        [ExcludeFromCodeCoverage]
        public DateTime ExpiresAt { get; set; }

        [ExcludeFromCodeCoverage]
        public bool Revoked { get; set; }
    }

}
