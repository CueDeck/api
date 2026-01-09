using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace ContextLib.Configuration
{
    public class SpectacleFixtureConfiguration : IEntityTypeConfiguration<SpectacleFixtureEntity>
    {
        public void Configure(EntityTypeBuilder<SpectacleFixtureEntity> builder)
        {
            // SpectacleFixture - Channel : Many to Many
            builder.HasMany(c => c.Channels)
                .WithMany(sf => sf.SpectacleFixtures)
                .UsingEntity<SpectacleFixtureConfigurationEntity>(
                    c => c.HasOne<ChannelEntity>()
                          .WithMany()
                          .HasForeignKey(fk => fk.IdChannel)
                          .OnDelete(DeleteBehavior.NoAction),
                    c => c.HasOne<SpectacleFixtureEntity>()
                          .WithMany()
                          .HasForeignKey(fk => fk.IdSpectacleFixture)
                          .OnDelete(DeleteBehavior.NoAction)
                );
        }
    }
}
