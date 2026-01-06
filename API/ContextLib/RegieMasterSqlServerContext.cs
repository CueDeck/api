using ContextLib.Configuration;
using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ContextLib
{
    public class RegieMasterSqlServerContext : IdentityDbContext<UserEntity, IdentityRole<long>, long>
    {
        public DbSet<UserEntity> UsersSet { get; set; }

        public DbSet<FixtureEntity> FixturesSet { get; set; }

        public DbSet<SpectacleEntity> SpectaclesSet { get; set; }

        public DbSet<ModeEntity> ModesSet { get; set; }

        public DbSet<SequenceEntity> SequencesSet { get; set; }

        public DbSet<SceneEntity> ScenesSet { get; set; }

        public DbSet<SpectacleFixtureEntity> SpectacleFixturesSet { get; set; }

        public DbSet<ChannelEntity> ChannelsSet { get; set; }

        /// <summary>
        /// Constructor for the application DB context
        /// </summary>
        /// <param name="options"> Options for the DB context. </param>
        public RegieMasterSqlServerContext(DbContextOptions<RegieMasterSqlServerContext> options)
            : base(options)
        {
            //Database.EnsureCreated(); // ensure DB is created at initialization
        }

        private static readonly PasswordHasher<UserEntity> hasher = new();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.
                UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=RegieMasterDb;Trusted_Connection=True;")
                .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RegieMasterSqlServerContext).Assembly);

            // Seed deterministic Identity users and roles
            modelBuilder.SeedDefaultUsersAndRoles();
        }
    }
}
