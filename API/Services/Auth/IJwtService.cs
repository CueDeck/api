using Entities;

namespace RegieMaster.Services.Auth
{
    public interface IJwtService
    {
        string GenerateAccessToken(UserEntity user);
        int ExpiresInSeconds { get; }
    }
}
