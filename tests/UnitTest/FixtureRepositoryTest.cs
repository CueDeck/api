using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Xunit;

namespace UnitTest
{
    public class FixtureRepositoryTest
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
        public async Task GetAllFixtures_ReturnsAll()
        {
            using var context = GetDbContext();
            context.FixturesSet.AddRange(
                new FixtureEntity { Id = 1, Name = "F1", Manufacturer = "Man", Reference = "Ref" },
                new FixtureEntity { Id = 2, Name = "F2", Manufacturer = "Man", Reference = "Ref" }
            );
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetAllFixtures(f => true);

            Assert.Equal(2, result.TotalCount);
        }

        [Fact]
        public async Task GetFixturesByName_ReturnsMatching()
        {
            using var context = GetDbContext();
            context.FixturesSet.AddRange(
                new FixtureEntity { Id = 1, Name = "Spotlight", Manufacturer = "Man", Reference = "Ref" },
                new FixtureEntity { Id = 2, Name = "Floodlight", Manufacturer = "Man", Reference = "Ref" },
                new FixtureEntity { Id = 3, Name = "Laser", Manufacturer = "Man", Reference = "Ref" }
            );
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetFixturesByName("light");

            Assert.Equal(2, result.TotalCount);
            Assert.Contains(result.Items, f => f.Name == "Spotlight");
            Assert.Contains(result.Items, f => f.Name == "Floodlight");
        }

        [Fact]
        public async Task GetFixturesByUser_ReturnsMatching()
        {
            using var context = GetDbContext();
            var user1 = new UserEntity { Id = 10, UserName = "U1" };
            var f1 = new FixtureEntity { Id = 1, Name = "F1", Manufacturer = "Man", Reference = "Ref", Users = new List<UserEntity> { user1 } };
            var f2 = new FixtureEntity { Id = 2, Name = "F2", Manufacturer = "Man", Reference = "Ref" }; // No user

            context.UsersSet.Add(user1);
            context.FixturesSet.AddRange(f1, f2);
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetFixturesByUser(10);

            Assert.Single(result.Items);
            Assert.Equal("F1", result.Items.First().Name);
        }

        [Fact]
        public async Task GetAllModes_ReturnsModesForFixture()
        {
            using var context = GetDbContext();
            context.ModesSet.AddRange(
                new ModeEntity { Id = 1, IdFixture = 100, Name = "Mode1" },
                new ModeEntity { Id = 2, IdFixture = 100, Name = "Mode2" },
                new ModeEntity { Id = 3, IdFixture = 200, Name = "Mode3" }
            );
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetAllModes(100);

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetCount_ReturnsTotal()
        {
            using var context = GetDbContext();
            context.FixturesSet.Add(new FixtureEntity { Id = 1, Name = "F", Manufacturer = "M", Reference = "R" });
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var count = await repo.GetCount();
            Assert.Equal(1, count);
        }

        [Fact]
        public async Task GetFixturesBySpectacle_ReturnsDistinctFixtures()
        {
            using var context = GetDbContext();
            var fixture = new FixtureEntity { Id = 1, Name = "F1", Manufacturer = "M", Reference = "R" };
            var mode = new ModeEntity { Id = 10, Fixture = fixture, IdFixture = 1, Name = "M1" };
            var sf = new SpectacleFixtureEntity { Id = 100, IdSpectacle = 50, Mode = mode, IdMode = 10 };

            context.FixturesSet.Add(fixture);
            context.ModesSet.Add(mode);
            context.SpectacleFixturesSet.Add(sf);
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetFixturesBySpectacle(50);

            Assert.Single(result);
            Assert.Equal(1, result.First().Id);
        }

        [Fact]
        public async Task GetFixturesByScene_ReturnsDistinctFixtures()
        {
            using var context = GetDbContext();
            var fixture = new FixtureEntity { Id = 1, Name = "F1", Manufacturer = "M", Reference = "R" };
            var mode = new ModeEntity { Id = 10, Fixture = fixture, IdFixture = 1, Name = "M1" };
            var sf = new SpectacleFixtureEntity { Id = 100, IdSpectacle = 50, Mode = mode, IdMode = 10 };
            var scene = new SceneEntity { Id = 5, Name = "S1", SpectacleFixtures = new List<SpectacleFixtureEntity> { sf } };

            context.FixturesSet.Add(fixture);
            context.ModesSet.Add(mode);
            context.SpectacleFixturesSet.Add(sf);
            context.ScenesSet.Add(scene);
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetFixturesByScene(5);

            Assert.Single(result);
            Assert.Equal(1, result.First().Id);
        }

        /*
        [Fact]
        public async Task GetUnusedFixtures_BySpectacle_ReturnsUnused()
        {
            using var context = GetDbContext();
        
            var f1 = new FixtureEntity { Id = 1, Name = "Used", Manufacturer = "M", Reference = "R" };
            var m1 = new ModeEntity { Id = 10, Fixture = f1, IdFixture = 1, Name = "M1" };
            var sf = new SpectacleFixtureEntity { Id = 100, IdSpectacle = 10, Mode = m1, IdMode = 10 };

            var f2 = new FixtureEntity { Id = 2, Name = "Unused", Manufacturer = "M", Reference = "R" };

            context.FixturesSet.AddRange(f1, f2);
            context.ModesSet.Add(m1);
            context.SpectacleFixturesSet.Add(sf);
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetUnusedFixtures(spectacleId: 10);

            Assert.Single(result);
            Assert.Equal("Unused", result.First().Name);
        }*/

        /*
        [Fact]
        public async Task GetUnusedFixtures_ByScene_ReturnsUnused()
        {
            using var context = GetDbContext();
            
            var f1 = new FixtureEntity { Id = 1, Name = "Used", Manufacturer = "M", Reference = "R" };
            var m1 = new ModeEntity { Id = 10, Fixture = f1, IdFixture = 1, Name = "M1" };
            var sf = new SpectacleFixtureEntity { Id = 100, IdSpectacle = 10, Mode = m1, IdMode = 10 };
            var scene = new SceneEntity { Id = 5, Name = "S1", SpectacleFixtures = new List<SpectacleFixtureEntity> { sf } };

            var f2 = new FixtureEntity { Id = 2, Name = "Unused", Manufacturer = "M", Reference = "R" };

            context.FixturesSet.AddRange(f1, f2);
            context.ModesSet.Add(m1);
            context.SpectacleFixturesSet.Add(sf);
            context.ScenesSet.Add(scene);
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetUnusedFixtures(sceneId: 5);

            Assert.Single(result);
            Assert.Equal("Unused", result.First().Name);
        }*/

        /*
        [Fact]
        public async Task GetUnusedFixtures_NoFilter_ReturnsAll()
        {
            using var context = GetDbContext();
            context.FixturesSet.AddRange(
                new FixtureEntity { Id = 1, Name = "F1", Manufacturer = "M", Reference = "R" },
                new FixtureEntity { Id = 2, Name = "F2", Manufacturer = "M", Reference = "R" }
            );
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetUnusedFixtures();

            Assert.Equal(2, result.Count());
        }*/

        [Fact]
        public async Task GetAllAsync_ReturnsAll()
        {
            using var context = GetDbContext();
            context.FixturesSet.AddRange(
                new FixtureEntity { Id = 1, Name = "F1", Manufacturer = "M", Reference = "R" },
                new FixtureEntity { Id = 2, Name = "F2", Manufacturer = "M", Reference = "R" }
            );
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetAllAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsWithIncludes()
        {
            using var context = GetDbContext();
            var f = new FixtureEntity { Id = 1, Name = "F", Manufacturer = "M", Reference = "R" };
            var u = new UserEntity { Id = 10, UserName = "User" };
            var m = new ModeEntity { Id = 100, Name = "Mode" };

            f.Users = new List<UserEntity> { u };
            f.Modes = new List<ModeEntity> { m };

            context.FixturesSet.Add(f);
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            var result = await repo.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Single(result.Users);
            Assert.Single(result.Modes);
        }

        [Fact]
        public async Task AddAsync_AddsEntity()
        {
            using var context = GetDbContext();
            var repo = new FixtureRepository(context);

            var result = await repo.AddAsync("NewF", "NewM", "NewR");
            await context.SaveChangesAsync();

            Assert.NotEqual(0, result.Id);
            Assert.Equal("NewF", result.Name);

            var inDb = await context.FixturesSet.FindAsync(result.Id);
            Assert.NotNull(inDb);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesEntity()
        {
            using var context = GetDbContext();
            var f = new FixtureEntity { Id = 1, Name = "Old", Manufacturer = "Old", Reference = "Old" };
            context.FixturesSet.Add(f);
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            await repo.UpdateAsync(1, "New", "New", "New");
            await context.SaveChangesAsync();

            var updated = await context.FixturesSet.FindAsync(1L);
            Assert.Equal("New", updated!.Name);
            Assert.Equal("New", updated.Manufacturer);
        }

        [Fact]
        public async Task DeleteAsync_RemovesEntity()
        {
            using var context = GetDbContext();
            var f = new FixtureEntity { Id = 1, Name = "Del", Manufacturer = "M", Reference = "R" };
            context.FixturesSet.Add(f);
            await context.SaveChangesAsync();

            var repo = new FixtureRepository(context);
            await repo.DeleteAsync(1);
            await context.SaveChangesAsync();

            Assert.Null(await context.FixturesSet.FindAsync(1L));
        }
    }
}
