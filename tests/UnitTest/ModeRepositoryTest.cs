using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Xunit;

namespace UnitTest
{
    public class ModeRepositoryTest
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
        public async Task GetAllModes_ReturnsAll()
        {
            using var context = GetDbContext();
            context.ModesSet.AddRange(
                new ModeEntity { Id = 1, Name = "Mode1" },
                new ModeEntity { Id = 2, Name = "Mode2" }
            );
            await context.SaveChangesAsync();

            var repo = new ModeRepository(context);
            var result = await repo.GetAllModes(m => true);
            Assert.Equal(2, result.TotalCount);
        }

        [Fact]
        public async Task GetModesByFixture_ReturnsMatching()
        {
            using var context = GetDbContext();
            context.ModesSet.AddRange(
                new ModeEntity { Id = 1, IdFixture = 100, Name = "Mode1" },
                new ModeEntity { Id = 2, IdFixture = 200, Name = "Mode2" },
                new ModeEntity { Id = 3, IdFixture = 100, Name = "Mode3" }
            );
            await context.SaveChangesAsync();

            var repo = new ModeRepository(context);
            var result = await repo.GetModesByFixture(100);

            Assert.Equal(2, result.TotalCount);
            Assert.All(result.Items, m => Assert.Equal(100, m.IdFixture));
        }
    }
}
