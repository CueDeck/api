using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Xunit;

namespace UnitTest
{
    public class SceneRepositoryTest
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
        public async Task GetScenesBySpectacle_ReturnsMatching()
        {
            using var context = GetDbContext();
            context.ScenesSet.AddRange(
                new SceneEntity { Id = 1, IdSpectacle = 10, Name = "S1" },
                new SceneEntity { Id = 2, IdSpectacle = 20, Name = "S2" },
                new SceneEntity { Id = 3, IdSpectacle = 10, Name = "S3" }
            );
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var result = await repo.GetScenesBySpectacle(10);
            Assert.Equal(2, result.TotalCount);
        }

        [Fact]
        public async Task GetScenesByName_ReturnsMatching()
        {
            using var context = GetDbContext();
            context.ScenesSet.AddRange(
                new SceneEntity { Id = 1, Name = "Intro" },
                new SceneEntity { Id = 2, Name = "Outro" }
            );
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var result = await repo.GetScenesByName("Int");
            Assert.Single(result.Items);
        }

        /*
        [Fact]
        public async Task AddFixture_AddsFixtureToScene_WhenValid()
        {
            using var context = GetDbContext();
            var scene = new SceneEntity { Id = 1, IdSpectacle = 100, Name = "Scene", SpectacleFixtures = new List<SpectacleFixtureEntity>() };
            var sf = new SpectacleFixtureEntity { Id = 50, IdSpectacle = 100, IdMode = 5, Mode = new ModeEntity { Id = 5, IdFixture = 200, Name = "Mode" } };
            
            context.ScenesSet.Add(scene);
            context.SpectacleFixturesSet.Add(sf);
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var result = await repo.AddFixture(1, 200, 5);

            Assert.True(result);
            var updatedScene = await context.ScenesSet.Include(s => s.SpectacleFixtures).FirstAsync();
            Assert.Single(updatedScene.SpectacleFixtures);
        }*/

        [Fact]
        public async Task RemoveFixture_RemovesFixtureFromScene()
        {
            using var context = GetDbContext();
            var sf = new SpectacleFixtureEntity { Id = 50, IdSpectacle = 100, Mode = new ModeEntity { Id = 5, IdFixture = 200, Name = "Mode" } };
            var scene = new SceneEntity { Id = 1, IdSpectacle = 100, Name = "Scene", SpectacleFixtures = new List<SpectacleFixtureEntity> { sf } };
            
            context.ScenesSet.Add(scene);
            context.SpectacleFixturesSet.Add(sf);
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var result = await repo.RemoveFixture(1, 200);

            Assert.True(result);
            var updatedScene = await context.ScenesSet.Include(s => s.SpectacleFixtures).FirstAsync();
            Assert.Empty(updatedScene.SpectacleFixtures);
        }

        /*
        [Fact]
        public async Task UpdateChannels_UpdatesChannels()
        {
            using var context = GetDbContext();
            var scene = new SceneEntity { Id = 1, Name = "Scene", Channels = new List<ChannelEntity>() };
            context.ScenesSet.Add(scene);
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var newChannels = new List<ChannelEntity>
            {
                new ChannelEntity { NumChannel = 100 },
                new ChannelEntity { NumChannel = 200 }
            };

            var result = await repo.UpdateChannels(1, newChannels);

            Assert.True(result);
            Assert.Equal(2, scene.Channels.Count);
        }*/

        [Fact]
        public async Task GetAllScenes_ReturnsFilteredResult()
        {
            using var context = GetDbContext();
            context.ScenesSet.AddRange(
                new SceneEntity { Id = 1, Name = "Scene A", IdSpectacle = 1 },
                new SceneEntity { Id = 2, Name = "Scene B", IdSpectacle = 1 },
                new SceneEntity { Id = 3, Name = "Scene A2", IdSpectacle = 2 }
            );
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);

            var result = await repo.GetAllScenes(s => s.Name.Contains("A"));

            Assert.Equal(2, result.TotalCount);
            Assert.Contains(result.Items, s => s.Name == "Scene A");
            Assert.Contains(result.Items, s => s.Name == "Scene A2");
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllScenes()
        {
            using var context = GetDbContext();
            context.ScenesSet.AddRange(
                new SceneEntity { Id = 1, Name = "S1" },
                new SceneEntity { Id = 2, Name = "S2" }
            );
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var result = await repo.GetAllAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsWithIncludes()
        {
            using var context = GetDbContext();
            var fixture = new FixtureEntity { Id = 99, Name = "F", Manufacturer = "M", Reference = "R" };
            var mode = new ModeEntity { Id = 5, Name = "Mode", Fixture = fixture };

            var scene = new SceneEntity { Id = 1, Name = "Target" };
            var spec = new SpectacleEntity { Id = 10, Name = "Spec" };
            var seq = new SequenceSceneEntity { Id = 50, Scene = scene };
            var sf = new SpectacleFixtureEntity { Id = 100, IdMode = 5, Mode = mode };
            var channel = new ChannelEntity { Id = 200, NumChannel = 1 };

            scene.Spectacle = spec;
            scene.SequenceScenes = new List<SequenceSceneEntity> { seq };
            scene.SpectacleFixtures = new List<SpectacleFixtureEntity> { sf };
            scene.Channels = new List<ChannelEntity> { channel };

            context.FixturesSet.Add(fixture);
            context.ModesSet.Add(mode);
            context.ScenesSet.Add(scene); 
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var result = await repo.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.NotNull(result.Spectacle);
            Assert.Single(result.SequenceScenes);
            Assert.Single(result.SpectacleFixtures);
            Assert.NotNull(result.SpectacleFixtures.First().Mode);
            Assert.NotNull(result.SpectacleFixtures.First().Mode.Fixture);
            Assert.Single(result.Channels);
        }

        [Fact]
        public async Task AddAsync_CreatesNewScene()
        {
            using var context = GetDbContext();
            var repo = new SceneRepository(context);
            var date = DateTime.Now;

            var result = await repo.AddAsync(10, "New Scene", 100, 2, 2, 255, date);
            await context.SaveChangesAsync();

            Assert.NotEqual(0, result.Id);
            Assert.Equal(10, result.IdSpectacle);
            Assert.Equal("New Scene", result.Name);
            Assert.Equal(100, result.Time);
            Assert.Equal(2, result.FadeIn);
            Assert.Equal(255, result.Intensity);
            
            var inDb = await context.ScenesSet.FindAsync(result.Id);
            Assert.NotNull(inDb);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesExistingScene()
        {
            using var context = GetDbContext();
            var scene = new SceneEntity { Id = 1, Name = "Old", Time = 0, Intensity = 0 };
            context.ScenesSet.Add(scene);
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var date = DateTime.Now;
            
            await repo.UpdateAsync(1, "Updated", 60, 1, 1, 100, date);
            await context.SaveChangesAsync();

            var loaded = await context.ScenesSet.FindAsync(1L);
            Assert.NotNull(loaded);
            Assert.Equal("Updated", loaded.Name);
            Assert.Equal(60, loaded.Time);
            Assert.Equal(100, loaded.Intensity);
        }

        [Fact]
        public async Task DeleteAsync_RemovesScene()
        {
            using var context = GetDbContext();
            var scene = new SceneEntity { Id = 1, Name = "Delete Me" };
            context.ScenesSet.Add(scene);
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            await repo.DeleteAsync(1);
            await context.SaveChangesAsync();

            Assert.Null(await context.ScenesSet.FindAsync(1L));
        }
    }
}
