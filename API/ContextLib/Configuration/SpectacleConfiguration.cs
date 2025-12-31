using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace ContextLib.Configuration
{
    public class SpectacleConfiguration : IEntityTypeConfiguration<SpectacleEntity>
    {
        public void Configure(EntityTypeBuilder<SpectacleEntity> builder)
        {
            builder.HasMany(sq => sq.Sequences)
                .WithOne(sp => sp.Spectacle)
                .HasForeignKey(fk => fk.IdSpectacle);

            // Spectacle - Scene : One to Many
            builder.HasMany(sc => sc.Scenes)
                .WithOne(sp => sp.Spectacle)
                .HasForeignKey(fk => fk.IdSpectacle);

            // Spectacle - SpectacleFixture : One to Many
            builder.HasMany(sf => sf.SpectacleFixtures)
                .WithOne(sp => sp.Spectacle)
                .HasForeignKey(fk => fk.IdSpectacle);
        }
    }
}
