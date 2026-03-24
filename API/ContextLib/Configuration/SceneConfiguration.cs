using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContextLib.Configuration
{
    public class SceneConfiguration : IEntityTypeConfiguration<SceneEntity>
    {
        public void Configure(EntityTypeBuilder<SceneEntity> builder)
        {
            // Scene - SpectacleFixture : Many to Many
            builder.HasMany(sf => sf.SpectacleFixtures)
                .WithMany(sc => sc.Scenes)
                .UsingEntity<SceneSpectacleFixtureEntity>(
                    ssf => ssf.HasOne<SpectacleFixtureEntity>()
                              .WithMany()
                              .HasForeignKey(fk => fk.IdSpectacleFixture)
                              .OnDelete(DeleteBehavior.Cascade),
                    ssf => ssf.HasOne<SceneEntity>()
                              .WithMany()
                              .HasForeignKey(fk => fk.IdScene)
                              .OnDelete(DeleteBehavior.Cascade) 
                );

            // Scene - Channel : Many to Many
            builder.HasMany(c => c.Channels)
                .WithMany(sc => sc.Scenes)
                .UsingEntity<ConfigurationEntity>(
                    c => c.HasOne<ChannelEntity>()
                          .WithMany()
                          .HasForeignKey(fk => fk.IdChannel)
                          .OnDelete(DeleteBehavior.Cascade),
                    c => c.HasOne<SceneEntity>()
                          .WithMany()
                          .HasForeignKey(fk => fk.IdScene)
                          .OnDelete(DeleteBehavior.Cascade),
                    c => c.HasOne<SpectacleFixtureEntity>()
                          .WithMany()
                          .HasForeignKey(fk => fk.IdSpectacleFixture)
                          .OnDelete(DeleteBehavior.Cascade)
                );

            // Scene - SequenceScene : Many to One
            builder.HasMany(ssc => ssc.SequenceScenes)
                .WithOne(sc => sc.Scene)
                .HasForeignKey(fk => fk.IdScene)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
