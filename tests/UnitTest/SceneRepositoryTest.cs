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

        [Fact]
        public async Task AddFixture_ReturnsFalse_WhenSceneOrFixtureMissing()
        {
            using var context = GetDbContext();
            // only add spectacle fixture, no scene
            var sf = new SpectacleFixtureEntity { Id = 5, IdMode = 1 };
            context.SpectacleFixturesSet.Add(sf);
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var result = await repo.AddFixture(1, 5, 0);

            Assert.False(result);
        }

        [Fact]
        public async Task AddFixture_ReturnsFalse_WhenAlreadyLinked()
        {
            using var context = GetDbContext();
            var mode = new ModeEntity { Id = 2, Name = "M2", IdFixture = 1 };
            var sf = new SpectacleFixtureEntity { Id = 6, IdMode = 2, Mode = mode };
            var scene = new SceneEntity { Id = 10, Name = "S", SpectacleFixtures = new List<SpectacleFixtureEntity> { sf } };

            context.ModesSet.Add(mode);
            context.SpectacleFixturesSet.Add(sf);
            context.ScenesSet.Add(scene);
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var result = await repo.AddFixture(10, 6, 0);

            Assert.False(result);
        }

        [Fact]
        public async Task AddFixture_AddsConfigurations_WhenMissing()
        {
            using var context = GetDbContext();
            // prepare mode with channels
            var ch1 = new ChannelEntity { Id = 20, NumChannel = 1, IdMode = 2 };
            var ch2 = new ChannelEntity { Id = 21, NumChannel = 2, IdMode = 2 };
            var mode = new ModeEntity { Id = 2, Name = "M", IdFixture = 1, Channels = new List<ChannelEntity> { ch1, ch2 } };
            var sf = new SpectacleFixtureEntity { Id = 7, IdMode = 2, Mode = mode };
            var scene = new SceneEntity { Id = 11, Name = "Scene11", SpectacleFixtures = new List<SpectacleFixtureEntity>() };

            context.ModesSet.Add(mode);
            context.ChannelsSet.AddRange(ch1, ch2);
            context.SpectacleFixturesSet.Add(sf);
            context.ScenesSet.Add(scene);
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var result = await repo.AddFixture(11, 7, 0);

            Assert.True(result);
            // persist additions made by AddFixture
            await context.SaveChangesAsync();

            var configs = await context.Set<ConfigurationEntity>().Where(c => c.IdScene == 11).ToListAsync();
            Assert.Equal(2, configs.Count);
            Assert.Contains(configs, c => c.IdChannel == 20);
            Assert.Contains(configs, c => c.IdChannel == 21);
        }

        [Fact]
        public async Task GetByIdWithConfigurations_ReturnsConfigurationsAndChannels()
        {
            using var context = GetDbContext();
            var scene = new SceneEntity { Id = 30, Name = "S30" };
            var spec = new SpectacleEntity { Id = 31, Name = "Spec31" };
            scene.Spectacle = spec;
            var chA = new ChannelEntity { Id = 100, NumChannel = 1, IdMode = 1 };
            var chB = new ChannelEntity { Id = 101, NumChannel = 2, IdMode = 1 };

            context.ScenesSet.Add(scene);
            context.SpectaclesSet.Add(spec);
            context.ChannelsSet.AddRange(chA, chB);
            // add join entries via Set<T>() to ensure EF tracks the join entity correctly in InMemory provider
            context.Set<ConfigurationEntity>().AddRange(new ConfigurationEntity { IdScene = 30, IdChannel = 100, Value = 0 },
                                                       new ConfigurationEntity { IdScene = 30, IdChannel = 101, Value = 0 });
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var (s, configs, channels) = await repo.GetByIdWithConfigurationsAsync(30);

            Assert.NotNull(s);
            Assert.NotNull(configs);
            Assert.NotNull(channels);
        }

        [Fact]
        public async Task GetCountBySpectacle_ReturnsCorrectCount()
        {
            using var context = GetDbContext();
            context.ScenesSet.AddRange(
                new SceneEntity { Id = 1, Name = "S1", IdSpectacle = 9 },
                new SceneEntity { Id = 2, Name = "S2", IdSpectacle = 9 },
                new SceneEntity { Id = 3, Name = "S3", IdSpectacle = 8 }
            );
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var count = await repo.GetCountBySpectacle(9);

            Assert.Equal(2, count);
        }

        [Fact]
        public async Task GetScenesBySequence_ReturnsTuples()
        {
            using var context = GetDbContext();
            var scene1 = new SceneEntity { Id = 201, Name = "A" };
            var scene2 = new SceneEntity { Id = 202, Name = "B" };
            var ss1 = new SequenceSceneEntity { Id = 301, IdSequence = 50, Scene = scene1, Classify = 0 };
            var ss2 = new SequenceSceneEntity { Id = 302, IdSequence = 50, Scene = scene2, Classify = 1 };

            context.ScenesSet.AddRange(scene1, scene2);
            context.SequenceScenesSet.AddRange(ss1, ss2);
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var page = await repo.GetScenesBySequence(50);

            Assert.Equal(2, page.TotalCount);
            Assert.Equal(2, page.Items.Count());
            Assert.Contains(page.Items, t => t.IdSequenceScene == 301 && t.Scene.Id == 201);
        }

        [Fact]
        public async Task Update_ReturnsNull_WhenNotFound()
        {
            using var context = GetDbContext();
            var repo = new SceneRepository(context);

            var res = await repo.Update(999, new SceneEntity { Id = 999, Name = "X" });

            Assert.Null(res);
        }

        [Fact]
        public async Task Update_UpdatesScalarProperties()
        {
            using var context = GetDbContext();
            var scene = new SceneEntity { Id = 400, Name = "Old", Time = 10, Intensity = 50 };
            context.ScenesSet.Add(scene);
            await context.SaveChangesAsync();

            var repo = new SceneRepository(context);
            var updated = new SceneEntity { Name = "New", Time = 99, Intensity = 10 };

            var res = await repo.Update(400, updated);

            Assert.NotNull(res);
            Assert.Equal("New", res.Name);
            Assert.Equal(99, res.Time);
            Assert.Equal(10, res.Intensity);
        }
    }
}
