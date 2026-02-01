using ContextLib.Configuration;
using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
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
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {         
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            string ROLE_ADMIN_ID = Guid.NewGuid().ToString();
            string ROLE_USER_ID = Guid.NewGuid().ToString();

            builder.Entity<IdentityRole<long>>().HasData(
                new IdentityRole<long> { Id = 1, Name = "ADMIN", NormalizedName = "ADMIN"  },
                new IdentityRole<long> { Id = 2, Name = "USER", NormalizedName = "USER" }
            );

            builder.ApplyConfigurationsFromAssembly(typeof(RegieMasterDbContext).Assembly);
        }
    }
}