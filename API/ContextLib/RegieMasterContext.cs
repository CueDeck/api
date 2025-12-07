using Microsoft.EntityFrameworkCore;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public RegieMasterContext() : base()
        { }


        public RegieMasterContext(DbContextOptions<RegieMasterContext> options) : base(options)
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
            // User
            // User - Fixture : Many to Many
            modelBuilder.Entity<UserEntity>()
                .HasMany(f => f.Fixtures)
                .WithMany(u => u.Users)
                .UsingEntity<UserFixtureEntity>(
                    us => us.HasOne<FixtureEntity>().WithMany().HasForeignKey(fk => fk.IdFixture),
                    us => us.HasOne<UserEntity>().WithMany().HasForeignKey(fk => fk.IdUser)
                    );

            // User - Spectacle : Many to Many
            modelBuilder.Entity<UserEntity>()
                .HasMany(s => s.Spectacles)
                .WithMany(u => u.Users)
                .UsingEntity<UserSpectacleEntity>(
                    us => us.HasOne<SpectacleEntity>().WithMany().HasForeignKey(fk => fk.IdSpectacle),
                    us => us.HasOne<UserEntity>().WithMany().HasForeignKey(fk => fk.IdUser)
                    );

            // Fixture
            // Fixture - Mode : One to Many
            modelBuilder.Entity<FixtureEntity>()
                .HasMany(m => m.Modes)
                .WithOne(f => f.Fixture)
                .HasForeignKey(fk => fk.IdFixture);

            // Spectacle
            // Spectacle - Sequence : One to Many
            modelBuilder.Entity<SpectacleEntity>()
                .HasMany(sq => sq.Sequences)
                .WithOne(sp => sp.Spectacle)
                .HasForeignKey(fk => fk.IdSpectacle);

            // Spectacle - Scene : One to Many
            modelBuilder.Entity<SpectacleEntity>()
                .HasMany(sc => sc.Scenes)
                .WithOne(sp => sp.Spectacle)
                .HasForeignKey(fk => fk.IdSpectacle);

            // Spectacle - SpectacleFixture : One to Many
            modelBuilder.Entity<SpectacleEntity>()
                .HasMany(sf => sf.SpectacleFixtures)
                .WithOne(sp => sp.Spectacle)
                .HasForeignKey(fk => fk.IdSpectacle);

            // Mode
            // Mode - SpectacleFixture : One to Many
            modelBuilder.Entity<ModeEntity>()
                .HasMany(sf => sf.SpectacleFixtures)
                .WithOne(m => m.Mode)
                .HasForeignKey(fk => fk.IdMode);

            // Mode - Channel : One to Many
            modelBuilder.Entity<ModeEntity>()
                .HasMany(c => c.Channels)
                .WithOne(m => m.Mode)
                .HasForeignKey(fk => fk.IdMode);

            // Sequence
            // Sequence - Scene : Many to Many
            modelBuilder.Entity<SequenceEntity>()
                .HasMany(s => s.Scenes)
                .WithMany(sq => sq.Sequences)
                .UsingEntity<SequenceSceneEntity>(
                    ss => ss.HasOne<SceneEntity>().WithMany().HasForeignKey(fk => fk.IdScene),
                    ss => ss.HasOne<SequenceEntity>().WithMany().HasForeignKey(fk => fk.IdSequence)
                    );

            // Scene
            // Scene - SpectacleFixture : Many to Many
            modelBuilder.Entity<SceneEntity>()
                .HasMany(sf => sf.SpectacleFixtures)
                .WithMany(sc => sc.Scenes)
                .UsingEntity<SceneSpectacleFixtureEntity>(
                    ssf => ssf.HasOne<SpectacleFixtureEntity>().WithMany().HasForeignKey(fk => fk.IdSpectacleFixture),
                    ssf => ssf.HasOne<SceneEntity>().WithMany().HasForeignKey(fk => fk.IdScene)
                    );

            // Scene - Channel : Many to Many
            modelBuilder.Entity<SceneEntity>()
                .HasMany(c => c.Channels)
                .WithMany(sc => sc.Scenes)
                .UsingEntity<ConfigurationEntity>(
                    c => c.HasOne<ChannelEntity>().WithMany().HasForeignKey(fk => fk.IdChannel),
                    c => c.HasOne<SceneEntity>().WithMany().HasForeignKey(fk => fk.IdScene)
                    );

            // Composite Keys
            modelBuilder.Entity<UserFixtureEntity>()
                .HasKey(uf => new { uf.IdUser, uf.IdFixture });

            modelBuilder.Entity<UserSpectacleEntity>()
                .HasKey(us => new { us.IdUser, us.IdSpectacle });

            modelBuilder.Entity<SequenceSceneEntity>()
                .HasKey(ss => new { ss.IdSequence, ss.IdScene });

            modelBuilder.Entity<SceneSpectacleFixtureEntity>()
                .HasKey(ssf => new { ssf.IdScene, ssf.IdSpectacleFixture });

            modelBuilder.Entity<ConfigurationEntity>()
                .HasKey(c => new { c.IdScene, c.IdChannel });
        }
    }
}
