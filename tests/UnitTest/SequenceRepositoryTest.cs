using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Xunit;

namespace UnitTest
{
    public class SequenceRepositoryTest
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
        public async Task GetSequencesBySpectacle_ReturnsMatching()
        {
            using var context = GetDbContext();
            var seq1 = new SequenceEntity { Id = 1, Name = "Seq1" };
            var seq2 = new SequenceEntity { Id = 2, Name = "Seq2" };

            var ss1 = new SequenceSpectacleEntity { IdSpectacle = 10, Sequence = seq1 };
            var ss2 = new SequenceSpectacleEntity { IdSpectacle = 20, Sequence = seq2 };

            seq1.SequenceSpectacles = new List<SequenceSpectacleEntity> { ss1 };
            seq2.SequenceSpectacles = new List<SequenceSpectacleEntity> { ss2 };

            context.SequencesSet.AddRange(seq1, seq2);
            await context.SaveChangesAsync();

            var repo = new SequenceRepository(context);
            var result = await repo.GetSequencesBySpectacle(10);
            
            Assert.Single(result.Items);
            Assert.Equal("Seq1", result.Items.First().Name);
        }

        [Fact]
        public async Task AddAsync_AddsSequence()
        {
            using var context = GetDbContext();
            var repo = new SequenceRepository(context);
            var date = DateOnly.FromDateTime(DateTime.Now);

            var result = await repo.AddAsync(100, "NewSeq", date, date);
            await context.SaveChangesAsync();

            Assert.NotNull(result);
            Assert.Equal("NewSeq", result.Name);
            Assert.Equal(1, await context.SequencesSet.CountAsync());
        }

        [Fact]
        public async Task DeleteAsync_RemovesSequence()
        {
            using var context = GetDbContext();
            var seq = new SequenceEntity { Id = 1, Name = "To Delete" };
            context.SequencesSet.Add(seq);
            await context.SaveChangesAsync();

            var repo = new SequenceRepository(context);
            await repo.DeleteAsync(1);
            await context.SaveChangesAsync();

            Assert.Equal(0, await context.SequencesSet.CountAsync());
        }

        /*
        [Fact]
        public async Task GetAllSequences_ReturnsFilteredResult()
        {
            using var context = GetDbContext();
            context.SequencesSet.AddRange(
                new SequenceEntity { Id = 1, Name = "Alpha" },
                new SequenceEntity { Id = 2, Name = "Beta" },
                new SequenceEntity { Id = 3, Name = "Alpha 2" }
            );
            await context.SaveChangesAsync();

            var repo = new SequenceRepository(context);
            var result = await repo.GetAllSequences(s => s.Name.StartsWith("Alpha"));

            Assert.Equal(2, result.TotalCount);
            Assert.Contains(result.Items, s => s.Name == "Alpha");
            Assert.Contains(result.Items, s => s.Name == "Alpha 2");
        }*/

        [Fact]
        public async Task GetSequencesByName_ReturnsMatching()
        {
            using var context = GetDbContext();
            context.SequencesSet.AddRange(
                new SequenceEntity { Id = 1, Name = "Opening" },
                new SequenceEntity { Id = 2, Name = "Closing" },
                new SequenceEntity { Id = 3, Name = "Open Door" }
            );
            await context.SaveChangesAsync();

            var repo = new SequenceRepository(context);
            var result = await repo.GetSequencesByName("Open");

            Assert.Equal(2, result.TotalCount);
            Assert.Contains(result.Items, s => s.Name == "Opening");
            Assert.Contains(result.Items, s => s.Name == "Open Door");
        }

        /*
        [Fact]
        public async Task GetAllAsync_ReturnsAll()
        {
            using var context = GetDbContext();
            context.SequencesSet.AddRange(
                new SequenceEntity { Id = 1, Name = "S1" },
                new SequenceEntity { Id = 2, Name = "S2" }
            );
            await context.SaveChangesAsync();

            var repo = new SequenceRepository(context);
            var result = await repo.GetAllAsync();

            Assert.Equal(2, result.Count());
        }*/

        [Fact]
        public async Task GetByIdAsync_ReturnsWithIncludes()
        {
            using var context = GetDbContext();
            var seq = new SequenceEntity { Id = 1, Name = "Seq" };
            var ss = new SequenceSpectacleEntity { IdSpectacle = 10, Sequence = seq };
            var sc = new SequenceSceneEntity { IdScene = 20, Sequence = seq };

            seq.SequenceSpectacles = new List<SequenceSpectacleEntity> { ss };
            seq.SequenceScenes = new List<SequenceSceneEntity> { sc };

            context.SequencesSet.Add(seq);
            await context.SaveChangesAsync();

            var repo = new SequenceRepository(context);
            var result = await repo.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Single(result.SequenceSpectacles);
            Assert.Single(result.SequenceScenes);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesEntity()
        {
            using var context = GetDbContext();
            var date = DateOnly.FromDateTime(DateTime.Now);
            var seq = new SequenceEntity { Id = 1, Name = "Old", DateCreation = date, DateLastModification = date };
            context.SequencesSet.Add(seq);
            await context.SaveChangesAsync();

            var repo = new SequenceRepository(context);
            var newDate = date.AddDays(1);
            await repo.UpdateAsync(1, "Updated", date, newDate);
            await context.SaveChangesAsync();

            var updated = await context.SequencesSet.FindAsync(1L);
            Assert.Equal("Updated", updated!.Name);
            Assert.Equal(newDate, updated.DateLastModification);
        }
    }
}
