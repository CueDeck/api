using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Xunit;

namespace UnitTest
{
    public class SpectacleRepositoryTest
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
        public async Task GetSpectaclesByName_ReturnsMatching()
        {
            using var context = GetDbContext();
            context.SpectaclesSet.AddRange(
                new SpectacleEntity { Id = 1, Name = "Show 1" },
                new SpectacleEntity { Id = 2, Name = "Concert" }
            );
            await context.SaveChangesAsync();

            var repo = new SpectacleRepository(context);
            var result = await repo.GetSpectaclesByName("Show");

            Assert.Single(result.Items);
            Assert.Equal("Show 1", result.Items.First().Name);
        }

        [Fact]
        public async Task GetSpectaclesByUser_ReturnsMatching()
        {
            using var context = GetDbContext();
            var user = new UserEntity { Id = 10 };
            var s1 = new SpectacleEntity { Id = 1, Name = "S1", Users = new List<UserEntity> { user } };
            var s2 = new SpectacleEntity { Id = 2, Name = "S2" };

            context.UsersSet.Add(user);
            context.SpectaclesSet.AddRange(s1, s2);
            await context.SaveChangesAsync();

            var repo = new SpectacleRepository(context);
            var result = await repo.GetSpectaclesByUser(10); 

            Assert.Single(result.Items);
            Assert.Equal("S1", result.Items.First().Name);
        }

        [Fact]
        public async Task AddAsync_AddsSpectacle()
        {
            using var context = GetDbContext();
            var repo = new SpectacleRepository(context);

            var result = await repo.AddAsync("New Spectacle");
            await context.SaveChangesAsync();

            Assert.NotNull(result);
            Assert.Equal("New Spectacle", result.Name);
            Assert.Equal(1, await context.SpectaclesSet.CountAsync());
        }

        [Fact]
        public async Task UpdateNameAsync_UpdatesName()
        {
            using var context = GetDbContext();
            var s = new SpectacleEntity { Id = 1, Name = "Old Name" };
            context.SpectaclesSet.Add(s);
            await context.SaveChangesAsync();

            var repo = new SpectacleRepository(context);
            await repo.UpdateNameAsync(1, "New Name");
            await context.SaveChangesAsync(); 
            
            Assert.Equal("New Name", s.Name);
        }

        [Fact]
        public async Task DeleteAsync_RemovesSpectacle()
        {
            using var context = GetDbContext();
            var s = new SpectacleEntity { Id = 1, Name = "To Delete" };
            context.SpectaclesSet.Add(s);
            await context.SaveChangesAsync();

            var repo = new SpectacleRepository(context);
            await repo.DeleteAsync(1);
            await context.SaveChangesAsync();

            Assert.Equal(0, await context.SpectaclesSet.CountAsync());
        }

        [Fact]
        public async Task GetAllSpectacles_ReturnsFilteredResult()
        {
            using var context = GetDbContext();
            context.SpectaclesSet.AddRange(
                new SpectacleEntity { Id = 1, Name = "Alpha" },
                new SpectacleEntity { Id = 2, Name = "Beta" },
                new SpectacleEntity { Id = 3, Name = "Alpha 2" }
            );
            await context.SaveChangesAsync();

            var repo = new SpectacleRepository(context);

            var result = await repo.GetAllSpectacles(s => s.Name.StartsWith("Alpha"));

            Assert.Equal(2, result.TotalCount);
            Assert.Contains(result.Items, s => s.Name == "Alpha");
            Assert.Contains(result.Items, s => s.Name == "Alpha 2");
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllSpectacles()
        {
            using var context = GetDbContext();
            context.SpectaclesSet.AddRange(
                new SpectacleEntity { Id = 1, Name = "S1" },
                new SpectacleEntity { Id = 2, Name = "S2" }
            );
            await context.SaveChangesAsync();

            var repo = new SpectacleRepository(context);
            var result = await repo.GetAllAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsWithIncludes()
        {
            using var context = GetDbContext();
            var spectacle = new SpectacleEntity { Id = 1, Name = "Full" };
            var scene = new SceneEntity { Id = 10, Name = "Scene1" };
            var user = new UserEntity { Id = 100, UserName = "User1", Email = "u@test.com" }; // Required props
            var specFixture = new SpectacleFixtureEntity { Id = 50, IdMode = 5 };

            spectacle.Scenes = new List<SceneEntity> { scene };
            spectacle.Users = new List<UserEntity> { user };
            spectacle.SpectacleFixtures = new List<SpectacleFixtureEntity> { specFixture };

            context.SpectaclesSet.Add(spectacle);
            await context.SaveChangesAsync();

            var repo = new SpectacleRepository(context);
            var result = await repo.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Single(result.Scenes);
            Assert.Single(result.Users);
            Assert.Single(result.SpectacleFixtures);
        }

        [Fact]
        public async Task GetFixturesBySpectacleIdAsync_ReturnsWithIncludes()
        {
            using var context = GetDbContext();
            var fixture = new FixtureEntity { Id = 200, Manufacturer = "M", Name = "N", Reference = "R" };
            var mode = new ModeEntity { Id = 5, Name = "Mode", Fixture = fixture };
            var sf1 = new SpectacleFixtureEntity { Id = 50, IdSpectacle = 1, IdMode = 5, Mode = mode };
            var sf2 = new SpectacleFixtureEntity { Id = 51, IdSpectacle = 2, IdMode = 5, Mode = mode };

            context.FixturesSet.Add(fixture); // Ensure fixture exists
            context.ModesSet.Add(mode);
            context.SpectacleFixturesSet.AddRange(sf1, sf2);
            await context.SaveChangesAsync();

            var repo = new SpectacleRepository(context);
            var result = await repo.GetFixturesBySpectacleIdAsync(1);

            Assert.Single(result);
            var item = result.First();
            Assert.Equal(50, item.Id);
            Assert.NotNull(item.Mode);
            Assert.Equal("Mode", item.Mode.Name);
            Assert.NotNull(item.Mode.Fixture);
            Assert.Equal("N", item.Mode.Fixture.Name);
        }
    }
}
