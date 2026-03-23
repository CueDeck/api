using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Xunit;

namespace UnitTest
{
    public class SpectacleFixtureRepositoryTest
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
        public async Task GetBySpectacle_ReturnsMatching()
        {
            using var context = GetDbContext();
            context.SpectacleFixturesSet.AddRange(
                new SpectacleFixtureEntity { Id = 1, IdSpectacle = 10 },
                new SpectacleFixtureEntity { Id = 2, IdSpectacle = 20 },
                new SpectacleFixtureEntity { Id = 3, IdSpectacle = 10 }
            );
            await context.SaveChangesAsync();

            var repo = new SpectacleFixtureRepository(context);
            var result = await repo.GetBySpectacle(10);
            
            Assert.Equal(2, result.TotalCount);
        }

        [Fact]
        public async Task GetByMode_ReturnsMatching()
        {
            using var context = GetDbContext();
            context.SpectacleFixturesSet.AddRange(
                new SpectacleFixtureEntity { Id = 1, IdSpectacle = 10, IdMode = 5 },
                new SpectacleFixtureEntity { Id = 2, IdSpectacle = 20, IdMode = 6 },
                new SpectacleFixtureEntity { Id = 3, IdSpectacle = 30, IdMode = 5 }
            );
            await context.SaveChangesAsync();

            var repo = new SpectacleFixtureRepository(context);
            var result = await repo.GetByMode(5);

            Assert.Equal(2, result.TotalCount);
            Assert.All(result.Items, item => Assert.Equal(5, item.IdMode));
        }

        [Fact]
        public async Task AddFixtureToSpectacleAsync_AddsEntity()
        {
            using var context = GetDbContext();
            var repo = new SpectacleFixtureRepository(context);

            await repo.AddFixtureToSpectacleAsync(100, 50, 1);
            await context.SaveChangesAsync(); 

            var added = await context.SpectacleFixturesSet.FirstOrDefaultAsync();
            Assert.NotNull(added);
            Assert.Equal(100, added.IdSpectacle);
            Assert.Equal(50, added.IdMode);
            Assert.Equal(1, added.Address);
        }

        [Fact]
        public async Task RemoveFixtureFromSpectacleAsync_RemovesEntity()
        {
            using var context = GetDbContext();
            var entity = new SpectacleFixtureEntity { Id = 5, IdSpectacle = 100 };
            context.SpectacleFixturesSet.Add(entity);
            await context.SaveChangesAsync();

            var repo = new SpectacleFixtureRepository(context);
            await repo.RemoveFixtureFromSpectacleAsync(5);
            await context.SaveChangesAsync();

            Assert.Empty(context.SpectacleFixturesSet);
        }

        [Fact]
        public async Task UpdateConfigs_ReturnsFalse_WhenFixtureDoesNotExist()
        {
            using var context = GetDbContext();
            var repo = new SpectacleFixtureRepository(context);

            var result = await repo.UpdateConfigs(999, new List<(long, int)> { (1, 10) });

            Assert.False(result);
        }

        [Fact]
        public async Task UpdateConfigs_UpdatesExistingConfigurations()
        {
            using var context = GetDbContext();

            var fixture = new SpectacleFixtureEntity { Id = 42, IdSpectacle = 1 };
            context.SpectacleFixturesSet.Add(fixture);

            var conf1 = new SpectacleFixtureConfigurationEntity { IdSpectacleFixture = 42, IdChannel = 100, Value = 5 };
            var conf2 = new SpectacleFixtureConfigurationEntity { IdSpectacleFixture = 42, IdChannel = 200, Value = 7 };
            context.SpectacleFixtureConfigurationsSet.AddRange(conf1, conf2);
            await context.SaveChangesAsync();

            var repo = new SpectacleFixtureRepository(context);

            var configs = new List<(long, int)> { (100, 11), (300, 9) }; // second channel doesn't exist

            var result = await repo.UpdateConfigs(42, configs);

            Assert.True(result);

            var updated = await context.SpectacleFixtureConfigurationsSet.FirstAsync(c => c.IdChannel == 100 && c.IdSpectacleFixture == 42);
            Assert.Equal(11, updated.Value);

            var notUpdated = await context.SpectacleFixtureConfigurationsSet.FirstAsync(c => c.IdChannel == 200 && c.IdSpectacleFixture == 42);
            Assert.Equal(7, notUpdated.Value);
        }
    }
}
