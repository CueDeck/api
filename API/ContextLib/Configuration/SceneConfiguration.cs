using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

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
                    ssf => ssf.HasOne<SpectacleFixtureEntity>().WithMany().HasForeignKey(fk => fk.IdSpectacleFixture),
                    ssf => ssf.HasOne<SceneEntity>().WithMany().HasForeignKey(fk => fk.IdScene)
                    );

            // Scene - Channel : Many to Many
            builder.HasMany(c => c.Channels)
                .WithMany(sc => sc.Scenes)
                .UsingEntity<ConfigurationEntity>(
                    c => c.HasOne<ChannelEntity>().WithMany().HasForeignKey(fk => fk.IdChannel),
                    c => c.HasOne<SceneEntity>().WithMany().HasForeignKey(fk => fk.IdScene)
                    );
        }
    }
}
