using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Xunit;

namespace UnitTest
{
    public class SequenceSceneRepositoryTest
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
        public async Task AddSceneToSequenceAsync_AddsRelation()
        {
            using var context = GetDbContext();
            var repo = new SequenceSceneRepository(context);

            await repo.AddSceneToSequenceAsync(1, 10, 5);
            await context.SaveChangesAsync();

            var added = await context.SequenceScenesSet.FirstOrDefaultAsync();
            Assert.NotNull(added);
            Assert.Equal(1, added.IdSequence);
            Assert.Equal(10, added.IdScene);
            Assert.Equal(5, added.Classify);
        }
        /*
        [Fact]
        public async Task RemoveSceneFromSequenceAsync_RemovesRelation()
        {
            using var context = GetDbContext();
            var entry = new SequenceSceneEntity { IdSequence = 1, IdScene = 10, Classify = 1 };
            context.SequenceScenesSet.Add(entry);
            await context.SaveChangesAsync();

            var repo = new SequenceSceneRepository(context);
            await repo.RemoveSceneFromSequenceAsync(10);
            
            await context.SaveChangesAsync();

            Assert.Empty(context.SequenceScenesSet);
        }*/
    }
}
