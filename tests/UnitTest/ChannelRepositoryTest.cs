using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Xunit;

namespace UnitTest
{
    public class ChannelRepositoryTest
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
        public async Task GetAllChannels_ReturnsAllChannels_WhenNoPredicateIsProvided()
        {
            using var context = GetDbContext();
            context.ChannelsSet.AddRange(
                new ChannelEntity { Id = 1, NumChannel = 100 },
                new ChannelEntity { Id = 2, NumChannel = 200 }
            );
            await context.SaveChangesAsync();

            var repository = new ChannelRepository(context);

            var result = await repository.GetAllChannels(c => true);

            Assert.Equal(2, result.TotalCount);
            Assert.Equal(2, result.Items.Count());
        }

        [Fact]
        public async Task GetChannelsByMode_ReturnsMatchingChannels()
        {
            using var context = GetDbContext();
            context.ChannelsSet.AddRange(
                new ChannelEntity { Id = 1, IdMode = 10, NumChannel = 100 },
                new ChannelEntity { Id = 2, IdMode = 20, NumChannel = 200 },
                new ChannelEntity { Id = 3, IdMode = 10, NumChannel = 150 }
            );
            await context.SaveChangesAsync();

            var repository = new ChannelRepository(context);

            var result = await repository.GetChannelsByMode(10);

            Assert.Equal(2, result.TotalCount);
            Assert.All(result.Items, c => Assert.Equal(10, c.IdMode));
        }

        [Fact]
        public async Task GetChannelsByScene_ReturnsMatchingChannels()
        {
            using var context = GetDbContext();
            var scene1 = new SceneEntity { Id = 100, Name = "Scene 1" };
            var scene2 = new SceneEntity { Id = 200, Name = "Scene 2" };

            var channel1 = new ChannelEntity { Id = 1, NumChannel = 100, Scenes = new List<SceneEntity> { scene1 } };
            var channel2 = new ChannelEntity { Id = 2, NumChannel = 200, Scenes = new List<SceneEntity> { scene2 } };
            var channel3 = new ChannelEntity { Id = 3, NumChannel = 300, Scenes = new List<SceneEntity> { scene1, scene2 } };

            context.ChannelsSet.AddRange(channel1, channel2, channel3);
            await context.SaveChangesAsync();

            var repository = new ChannelRepository(context);
            
            var result = await repository.GetChannelsByScene(100);

            Assert.Equal(2, result.TotalCount); 
            Assert.Contains(result.Items, c => c.Id == 1);
            Assert.Contains(result.Items, c => c.Id == 3);
            Assert.DoesNotContain(result.Items, c => c.Id == 2);
        }
    }
}
