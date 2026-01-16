using Microsoft.EntityFrameworkCore;
using Entities;

namespace ContextLib
{
    public class RegieMasterContext : DbContext
    {
        public DbSet<UserEntity> UsersSet { get; set; }

        public DbSet<FixtureEntity> FixturesSet { get; set; }

        public DbSet<SpectacleEntity> SpectaclesSet { get; set; }

        public DbSet<ModeEntity> ModesSet { get; set; }

        public DbSet<SequenceEntity> SequencesSet { get; set; }

        public DbSet<SceneEntity> ScenesSet { get; set; }

        public DbSet<SpectacleFixtureEntity> SpectacleFixturesSet { get; set; }

        public DbSet<ChannelEntity> ChannelsSet { get; set; }

        public DbSet<SequenceSceneEntity> SequenceScenesSet { get; set; }

        public DbSet<ConfigurationEntity> ConfigurationsSet { get; set; }

        public RegieMasterContext() : base()
        { }


        public RegieMasterContext(DbContextOptions<RegieMasterDbContext> options) : base(options)
        { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=RegieMaster.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RegieMasterDbContext).Assembly);
        }
    }
}
