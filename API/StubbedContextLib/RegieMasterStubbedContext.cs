using ContextLib;
using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StubbedContextLib
{
    public class RegieMasterStubbedContext : RegieMasterDbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        private static readonly PasswordHasher<UserEntity> hasher = new();

        public RegieMasterStubbedContext(DbContextOptions<RegieMasterDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed a minimal coherent graph to validate migrations and database creation
            var admin = new UserEntity
            {
                Id = 1,
                UserName = "admin",
                Email = "admin@example.com",
                IsAdmin = true
            };

            admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");

            var user = new UserEntity
            {
                Id = 2,
                UserName = "tech",
                Email = "user@example.com",
                IsAdmin = false
            };

            user.PasswordHash = hasher.HashPassword(user, "tech123");

            modelBuilder.Entity<UserEntity>().HasData(admin, user);

            modelBuilder.Entity<FixtureEntity>().HasData(
                new FixtureEntity { Id = 1, Name = "Wash 200", Manufacturer = "BeamCo", Reference = "BW-200" },
                new FixtureEntity { Id = 2, Name = "Spot 150", Manufacturer = "LightWorks", Reference = "SP-150" }
            );

            modelBuilder.Entity<ModeEntity>().HasData(
                new ModeEntity { Id = 1, Name = "RGB 12ch", IdFixture = 1 },
                new ModeEntity { Id = 2, Name = "Basic 8ch", IdFixture = 2 }
            );

            modelBuilder.Entity<SpectacleEntity>().HasData(
                new SpectacleEntity { Id = 1, Name = "Demo Show" }
            );

            modelBuilder.Entity<SpectacleFixtureEntity>().HasData(
                new SpectacleFixtureEntity { Id = 1, Address = 1, IdSpectacle = 1, IdMode = 1 },
                new SpectacleFixtureEntity { Id = 2, Address = 17, IdSpectacle = 1, IdMode = 2 }
            );

            modelBuilder.Entity<ChannelEntity>().HasData(
                new ChannelEntity { Id = 1, Type = ChannelType.RED, IsTechnical = false, NumChannel = 1, IdMode = 1 },
                new ChannelEntity { Id = 2, Type = ChannelType.GREEN, IsTechnical = false, NumChannel = 2, IdMode = 1 },
                new ChannelEntity { Id = 3, Type = ChannelType.BLUE, IsTechnical = false, NumChannel = 3, IdMode = 1 },
                new ChannelEntity { Id = 4, Type = ChannelType.RED, IsTechnical = true, NumChannel = 1, IdMode = 2 }
            );

            modelBuilder.Entity<SequenceEntity>().HasData(
                new SequenceEntity
                {
                    Id = 1,
                    Name = "Opening",
                    DateCreation = new DateOnly(2024, 1, 1),
                    DateLastModification = new DateOnly(2024, 1, 5)
                }
            );

            modelBuilder.Entity<SceneEntity>().HasData(
                new SceneEntity
                {
                    Id = 1,
                    Name = "Scene 1",
                    Time = 60,
                    FadeIn = 5,
                    FadeOut = 5,
                    Intensity = 80,
                    Date = new DateTime(2024, 1, 10),
                    IdSpectacle = 1
                },
                new SceneEntity
                {
                    Id = 2,
                    Name = "Scene 2",
                    Time = 45,
                    FadeIn = 3,
                    FadeOut = 4,
                    Intensity = 70,
                    Date = new DateTime(2024, 1, 12),
                    IdSpectacle = 1
                }
            );

            modelBuilder.Entity<UserFixtureEntity>().HasData(
                new UserFixtureEntity { IdUser = 1, IdFixture = 1 },
                new UserFixtureEntity { IdUser = 2, IdFixture = 2 }
            );

            modelBuilder.Entity<UserSpectacleEntity>().HasData(
                new UserSpectacleEntity { IdUser = 1, IdSpectacle = 1 },
                new UserSpectacleEntity { IdUser = 2, IdSpectacle = 1 }
            );

            modelBuilder.Entity<SequenceSceneEntity>().HasData(
                new SequenceSceneEntity { IdSequence = 1, IdScene = 1, Classify = 1 },
                new SequenceSceneEntity { IdSequence = 1, IdScene = 2, Classify = 2 }
            );

            modelBuilder.Entity<SceneSpectacleFixtureEntity>().HasData(
                new SceneSpectacleFixtureEntity { IdScene = 1, IdSpectacleFixture = 1 },
                new SceneSpectacleFixtureEntity { IdScene = 2, IdSpectacleFixture = 2 }
            );

            modelBuilder.Entity<ConfigurationEntity>().HasData(
                new ConfigurationEntity { IdScene = 1, IdChannel = 1, Value = 255 },
                new ConfigurationEntity { IdScene = 1, IdChannel = 2, Value = 200 },
                new ConfigurationEntity { IdScene = 1, IdChannel = 3, Value = 180 },
                new ConfigurationEntity { IdScene = 2, IdChannel = 4, Value = 220 }
            );

        }
    }
}
