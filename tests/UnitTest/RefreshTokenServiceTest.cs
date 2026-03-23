using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using RegieMaster.Services.Auth;
using System.Linq;
using Xunit;

namespace UnitTest
{
    public class RefreshTokenServiceTest
    {
        private RegieMasterDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<RegieMasterDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;
            return new RegieMasterDbContext(options);
        }

        [Fact]
        public async System.Threading.Tasks.Task GenerateAsync_CreatesToken_ForUser()
        {
            using var ctx = GetDbContext();
            var user = new UserEntity { Id = 7, Email = "u@t" };
            ctx.Users.Add(user);
            await ctx.SaveChangesAsync();

            var svc = new RefreshTokenService(ctx);
            var token = await svc.GenerateAsync(user);

            Assert.False(string.IsNullOrWhiteSpace(token));
            var stored = ctx.Set<RefreshToken>().FirstOrDefault(r => r.Token == token);
            Assert.NotNull(stored);
            Assert.Equal(7, stored.UserId);
        }

        [Fact]
        public async System.Threading.Tasks.Task ValidateAsync_ReturnsUser_WhenValid()
        {
            using var ctx = GetDbContext();
            var user = new UserEntity { Id = 8, Email = "v@t" };
            ctx.Users.Add(user);
            await ctx.SaveChangesAsync();

            var svc = new RefreshTokenService(ctx);
            var token = await svc.GenerateAsync(user);

            var validated = await svc.ValidateAsync(token);
            Assert.NotNull(validated);
            Assert.Equal(8, validated.Id);
        }

        [Fact]
        public async System.Threading.Tasks.Task RotateAsync_ReplacesToken_AndRevokesOld()
        {
            using var ctx = GetDbContext();
            var user = new UserEntity { Id = 9, Email = "r@t" };
            ctx.Users.Add(user);
            await ctx.SaveChangesAsync();

            var svc = new RefreshTokenService(ctx);
            var old = await svc.GenerateAsync(user);
            var newToken = await svc.RotateAsync(old);

            Assert.False(string.IsNullOrWhiteSpace(newToken));
            var oldEntry = ctx.Set<RefreshToken>().FirstOrDefault(r => r.Token == old);
            var newEntry = ctx.Set<RefreshToken>().FirstOrDefault(r => r.Token == newToken);
            Assert.NotNull(oldEntry);
            Assert.True(oldEntry.Revoked);
            Assert.NotNull(newEntry);
            Assert.False(newEntry.Revoked);
        }
    }
}
