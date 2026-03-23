using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Shared;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace UnitTest
{
    public class GenericRepositoryTest
    {
        private RegieMasterDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<RegieMasterDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;
            return new RegieMasterDbContext(options);
        }

        [Fact]
        public async Task Insert_And_GetById_Works()
        {
            using var ctx = GetDbContext();
            var repo = new GenericRepository<SceneEntity>(ctx);
            var scene = new SceneEntity { Name = "G1" };
            var inserted = await repo.Insert(scene);
            await ctx.SaveChangesAsync();

            Assert.NotNull(inserted);
            Assert.NotEqual(0, inserted.Id);

            var byId = await repo.GetById(inserted.Id);
            Assert.NotNull(byId);
            Assert.Equal("G1", byId.Name);
        }

        [Fact]
        public async Task GetAll_And_Find_ReturnsPaging()
        {
            using var ctx = GetDbContext();
            ctx.ScenesSet.AddRange(new List<SceneEntity>
            {
                new SceneEntity { Name = "A" },
                new SceneEntity { Name = "B" },
                new SceneEntity { Name = "A2" }
            });
            await ctx.SaveChangesAsync();

            var repo = new GenericRepository<SceneEntity>(ctx);
            var all = await repo.GetAll(null);
            Assert.Equal(3, all.TotalCount);

            var found = await repo.Find(s => s.Name.Contains("A"));
            Assert.Equal(2, found.TotalCount);
        }

        [Fact]
        public async Task Delete_Works()
        {
            using var ctx = GetDbContext();
            var scene = new SceneEntity { Name = "Before" };
            ctx.ScenesSet.Add(scene);
            await ctx.SaveChangesAsync();

            var repo = new GenericRepository<SceneEntity>(ctx);
            var deleted = await repo.Delete(scene.Id);
            Assert.True(deleted);
        }
    }
}
