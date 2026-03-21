using ContextLib.Configuration;
using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;

namespace ContextLib
{
    public class RegieMasterDbContext : IdentityDbContext<UserEntity, IdentityRole<long>, long>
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

        public DbSet<SpectacleFixtureConfigurationEntity> SpectacleFixtureConfigurationsSet { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<SequenceSpectacleEntity> SequenceSpectaclesSet { get; set; }



        /// <summary>
        /// Constructor for the application DB context
        /// </summary>
        /// <param name="options"> Options for the DB context. </param>
        public RegieMasterDbContext(DbContextOptions<RegieMasterDbContext> options)
            : base(options)
        {
        }

        [ExcludeFromCodeCoverage]
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.
                UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=RegieMasterDb;Trusted_Connection=True;")
                .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));            
            }             
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(RegieMasterDbContext).Assembly);
        }
    }
}