using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace RegieMaster.Services.Auth
{
    public class RefreshTokenService(RegieMasterDbContext context) : IRefreshTokenService
    {
        private readonly RegieMasterDbContext _context = context;

        public async Task<string> GenerateAsync(UserEntity user)
        {
            var token = new RefreshToken
            {
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            _context.Add(token);
            await _context.SaveChangesAsync();

            return token.Token;
        }

        public async Task<UserEntity?> ValidateAsync(string refreshToken)
        {
            var token = await _context.Set<RefreshToken>()
                .FirstOrDefaultAsync(t =>
                    t.Token == refreshToken &&
                    !t.Revoked &&
                    t.ExpiresAt > DateTime.UtcNow);

            if (token == null)
                return null;

            return await _context.Users.FindAsync(token.UserId);
        }

        public async Task<string> RotateAsync(string refreshToken)
        {
            var token = await _context.Set<RefreshToken>()
                .FirstAsync(t => t.Token == refreshToken);

            token.Revoked = true;

            var newToken = new RefreshToken
            {
                UserId = token.UserId,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            _context.Add(newToken);
            await _context.SaveChangesAsync();

            return newToken.Token;
        }
    }
}