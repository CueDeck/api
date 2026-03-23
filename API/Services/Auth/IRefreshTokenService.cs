using Entities;

namespace RegieMaster.Services.Auth
{
    public interface IRefreshTokenService
    {
        Task<string> GenerateAsync(UserEntity user);
        Task<UserEntity?> ValidateAsync(string refreshToken);
        Task<string> RotateAsync(string refreshToken);
    }
}
