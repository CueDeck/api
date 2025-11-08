using Microsoft.EntityFrameworkCore;
using Entities;
using Microsoft.Data.Sqlite;

namespace ContextLib
{
    public class RegieMasterContext : DbContext
    {
        public DbSet<SequenceEntity> SequencesSet { get; set; }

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
        }

    }
}
