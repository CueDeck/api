using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Xunit;

namespace UnitTest
{
    public class UserRepositoryTest
    {
        private RegieMasterDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<RegieMasterDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new RegieMasterDbContext(options);
            return context;
        }

        [Fact]
        public async Task GetAllUsers_ReturnsAllUsers_WhenNoPredicateIsProvided()
        {
            using var context = GetDbContext();
            context.UsersSet.AddRange(
                new UserEntity { UserName = "User1", Email = "user1@test.com" },
                new UserEntity { UserName = "User2", Email = "user2@test.com" }
            );
            await context.SaveChangesAsync();

            var repository = new UserRepository(context);

            var result = await repository.GetAllUsers(u => true);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count());
        }

        [Fact]
        public async Task GetUsersByName_ReturnsMatchingUsers_UsingContains()
        {
            using var context = GetDbContext();
            context.UsersSet.AddRange(
                new UserEntity { UserName = "Alpha", Email = "alpha@test.com" },
                new UserEntity { UserName = "Pharius", Email = "phant@test.com" },
                new UserEntity { UserName = "Beta", Email = "beta@test.com" }
            );
            await context.SaveChangesAsync();

            var repository = new UserRepository(context);

            // return Find(u => u.UserName!.Contains(nickname), index, count);
            // "Alpha" and "Pharius" but not "Beta"
            var result = await repository.GetUsersByName("ha");

            Assert.Equal(2, result.TotalCount);
            Assert.Contains(result.Items, u => u.UserName == "Alpha");
            Assert.Contains(result.Items, u => u.UserName == "Pharius");
            Assert.DoesNotContain(result.Items, u => u.UserName == "Beta");
        }
    }
}
