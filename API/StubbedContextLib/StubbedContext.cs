using ContextLib;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace StubbedContextLib
{
    public class StubbedContext : RegieMasterContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- 1. UserEntity Data ---
            modelBuilder.Entity<UserEntity>().HasData(
                new UserEntity { Id = 1, Email = "admin@regie.com", UserName = "AdminUser", Password = "hashed_admin_password", IsAdmin = true },
                new UserEntity { Id = 2, Email = "tech@regie.com", UserName = "TechUser", Password = "hashed_tech_password", IsAdmin = false }
            );

            // --- 2. FixtureEntity Data (Dépend de UserEntity si un utilisateur l'a créée) ---
            modelBuilder.Entity<FixtureEntity>().HasData(
                new FixtureEntity
                {
                    Id = 101,
                    Name = "Moving Head A",
                    Reference = "MH150",
                    Manufacturer = "LightCo",
                    StartingAddress = 1
                },
                new FixtureEntity
                {
                    Id = 102,
                    Name = "LED Wash B",
                    Reference = "LW-RGB",
                    Manufacturer = "ColorCorp",
                    StartingAddress = 16
                }
            );

            // --- 3. ChannelEntity Data (Dépend de FixtureEntity) ---
            modelBuilder.Entity<ChannelEntity>().HasData(
                // Channels pour Fixture 101 (Moving Head)
                 new ChannelEntity { FixtureId = 101, NumChannel = 1, Type = ChannelType.RED, IsTechnical = false },
                new ChannelEntity { FixtureId = 101, NumChannel = 2, Type = ChannelType.GREEN, IsTechnical = false },
                new ChannelEntity { FixtureId = 101, NumChannel = 3, Type = ChannelType.BLUE, IsTechnical = false },
                // Channels pour Fixture 102 (LED Wash)
                new ChannelEntity { FixtureId = 102, NumChannel = 1, Type = ChannelType.RED, IsTechnical = false },
                new ChannelEntity { FixtureId = 102, NumChannel = 2, Type = ChannelType.GREEN, IsTechnical = false },
                new ChannelEntity { FixtureId = 102, NumChannel = 3, Type = ChannelType.BLUE, IsTechnical = false }
            );

            // --- 4. SequenceEntity Data ---
            // On conserve les données existantes et on met à jour les dates.
            modelBuilder.Entity<SequenceEntity>().HasData(
                new SequenceEntity
                {
                    Id = 1,
                    Name = "Sequence Intro Spectacle",
                    DateCreation = new(2025, 01, 21),
                    DateLastModif = new(2025, 01, 21)
                },
                new SequenceEntity
                {
                    Id = 2,
                    Name = "Sequence Final Noir",
                    DateCreation = new(2025, 01, 21),
                    DateLastModif = new(2025, 01, 21)
                }
            );

            // --- 5. SceneEntity Data ---
            modelBuilder.Entity<SceneEntity>().HasData(
                new SceneEntity
                {
                    Id = 10,
                    Name = "Scene Lumière MAX",
                    Duree = 5000, // 5 secondes
                    FadeIN = 1000,
                    FadeOUT = 500,
                    Intensity = 255, // Intensité globale maximale
                    Date = new(2025, 01, 21)
                },
                new SceneEntity
                {
                    Id = 11,
                    Name = "Scene Ambiance Bleu",
                    Duree = 3000, // 3 secondes
                    FadeIN = 500,
                    FadeOUT = 500,
                    Intensity = 150, // Intensité globale modérée
                    Date = new(2025, 01, 21)
                }
            );

            modelBuilder.Entity<SceneSequenceEntity>().HasData(
                new SceneSequenceEntity
                {
                    Position = 1,
                    SequenceId = 1,
                    SceneId = 10,
                },
                new SceneSequenceEntity
                {
                    Position = 2,
                    SequenceId = 1,
                    SceneId = 11,
                }
                );

            // --- 6. ConfigEntity Data (Dépend de SceneEntity et ChannelEntity) ---
			// ConfigEntity utilise SceneId et NumChannel comme clés. 
            // Puisque ChannelEntity n'a pas de propriété 'NumChannel' simple, mais une clé composite (IdFixture, NumChannel),
            // il est probable que la propriété 'NumChannel' dans ConfigEntity soit en réalité une clé de substitution simple que vous avez omise,            // ou qu'il y ait une erreur dans la structure de ConfigEntity.
            // POUR QUE ÇA FONCTIONNE AVEC LA STRUCTURE ACTUELLE :
            // Je vais faire l'hypothèse que 'NumChannel' dans ConfigEntity est la Foreign Key vers la propriété 'Id' (long) de la table ChannelEntity, 
            // ce qui signifie que ChannelEntity *devrait* avoir une clé simple 'Id' en plus de sa clé composite naturelle. 
            // Étant donné qu'il n'y a pas de 'Id' dans ChannelEntity, je vais **temporairement forcer NumChannel à correspondre à la FixtureId**
            // pour illustrer le concept de données, en attendant votre clarification sur la véritable clé 'NumChannel'.

            // --- SCENE 10 (Lumière MAX) ---
            modelBuilder.Entity<ConfigEntity>().HasData(
                // Fixture 101, Channel 1 (Red) -> MAX (255)
                new ConfigEntity { SceneId = 10, FixtureId = 101, NumChannel = 1, Value = 255 },
                // Fixture 101, Channel 2 (Green) -> MAX (255)
                new ConfigEntity { SceneId = 10, FixtureId = 101, NumChannel = 2, Value = 255 },
                // Fixture 101, Channel 3 (Blue) -> MAX (255)
                new ConfigEntity { SceneId = 10, FixtureId = 101, NumChannel = 3, Value = 255 },

                // Fixture 102, Channel 1 (Red) -> MAX (255)
                new ConfigEntity { SceneId = 10, FixtureId = 102, NumChannel = 1, Value = 255 },
                // Fixture 102, Channel 2 (Green) -> MAX (255)
                new ConfigEntity { SceneId = 10, FixtureId = 102, NumChannel = 2, Value = 255 },
                // Fixture 102, Channel 3 (Blue) -> MAX (255)
                new ConfigEntity { SceneId = 10, FixtureId = 102, NumChannel = 3, Value = 255 }
            );

            // --- SCENE 11 (Ambiance Bleu) ---
            modelBuilder.Entity<ConfigEntity>().HasData(
                // Fixture 101, Channel 1 (Red) -> OFF (0)
                new ConfigEntity { SceneId = 11, FixtureId = 101, NumChannel = 1, Value = 0 },
                // Fixture 101, Channel 2 (Green) -> OFF (0)
                new ConfigEntity { SceneId = 11, FixtureId = 101, NumChannel = 2, Value = 0 },
                // Fixture 101, Channel 3 (Blue) -> Blue (MAX 255)
                new ConfigEntity { SceneId = 11, FixtureId = 101, NumChannel = 3, Value = 255 },

                // Fixture 102, Channel 1 (Red) -> OFF (0)
                new ConfigEntity { SceneId = 11, FixtureId = 102, NumChannel = 1, Value = 0 },
                // Fixture 102, Channel 2 (Green) -> OFF (0)
                new ConfigEntity { SceneId = 11, FixtureId = 102, NumChannel = 2, Value = 0 },
                // Fixture 102, Channel 3 (Blue) -> Blue (MAX 255)
                new ConfigEntity { SceneId = 11, FixtureId = 102, NumChannel = 3, Value = 255 }
            );
        }  
    }
}
