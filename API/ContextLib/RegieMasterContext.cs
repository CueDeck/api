using Microsoft.EntityFrameworkCore;
using Entities;
using Microsoft.Data.Sqlite;

namespace ContextLib
{
    public class RegieMasterContext : DbContext
    {
        public DbSet<SequenceEntity> SequencesSet { get; set; }

        public DbSet<UserEntity> UsersSet { get; set; }

        public DbSet<SceneEntity> SceneSet { get; set; }

        public DbSet<ChannelEntity> ChannelSet { get; set; }

        public DbSet<FixtureEntity> FixtureSet { get; set; } 

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=lol.db");

            //var connection = new SqliteConnection("DataSource=:memory:");
            //connection.Open();
            //optionsBuilder.UseSqlite(connection);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Initialisation de la relation Many-to-Many entre SceneEntity et ChannelEntity par ConfigEntity en faisant une reltion One-to-Many pour les deux entités
            // Obligation de passer par config pour avoir les channels
            modelBuilder.Entity<SceneEntity>()
                        .HasMany<ChannelEntity>()
                        .WithMany()
                        .UsingEntity<ConfigEntity>();

            modelBuilder.Entity<ConfigEntity>()
                        .HasOne(i => i.Scene)
                        .WithMany(cs => cs.Configs);

            modelBuilder.Entity<ConfigEntity>()
                        .HasOne(i => i.Channel)
                        .WithMany(cc => cc.Configs);

            // Initialisation de la relation Many-to-Many entre SceneEntity et SequenceEntity par SceneSequenceEntity en faisant une reltion One-to-Many pour les deux entités
            modelBuilder.Entity<SceneEntity>()
                        .HasMany<SequenceEntity>()
                        .WithMany()
                        .UsingEntity<SceneSequenceEntity>();

            modelBuilder.Entity<SceneSequenceEntity>()
                        .HasOne(i => i.Scene)
                        .WithMany(cs => cs.Contenirs);

            modelBuilder.Entity<SceneSequenceEntity>()
                        .HasOne(i => i.Sequence)
                        .WithMany(cs => cs.Contenirs);

            // Initialisation de la relation Many-to-Many entre UserEntity et SceneEntity
            modelBuilder.Entity<UserEntity>()
                        .HasMany(s => s.Scenes)
                        .WithMany(us => us.Users)
                        .UsingEntity<UserSceneEntity>();

            // Initialisation de la relation Many-to-Many entre UserEntity et FixtureEntity
            modelBuilder.Entity<UserEntity>()
                        .HasMany(f => f.Fixtures)
                        .WithMany(us => us.Users)
                        .UsingEntity<UserFixtureEntity>();

            // Initialisation de la relation Many-to-Many entre UserEntity et SequenceEntity
            modelBuilder.Entity<UserEntity>()
                        .HasMany(s => s.Sequences)
                        .WithMany(us => us.Users)
                        .UsingEntity<UserSequenceEntity>();
        }

    }
}
