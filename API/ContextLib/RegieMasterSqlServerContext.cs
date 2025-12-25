using Entities;
using Microsoft.EntityFrameworkCore;

namespace ContextLib
{
    public class RegieMasterSqlServerContext : DbContext
    {
        public DbSet<UserEntity> UsersSet { get; set; }

        public DbSet<FixtureEntity> FixturesSet { get; set; }

        public DbSet<SpectacleEntity> SpectaclesSet { get; set; }

        public DbSet<ModeEntity> ModesSet { get; set; }

        public DbSet<SequenceEntity> SequencesSet { get; set; }

        public DbSet<SceneEntity> ScenesSet { get; set; }

        public DbSet<SpectacleFixtureEntity> SpectacleFixturesSet { get; set; }

        public DbSet<ChannelEntity> ChannelsSet { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=RegieMasterDb;Trusted_Connection=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

        }
    }
}
