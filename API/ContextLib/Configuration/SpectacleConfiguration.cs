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
            // Spectacle - SequenceSpectacle : One to Many
            builder.HasMany(sqs => sqs.SequenceSpectacles)
                .WithOne(sp => sp.Spectacle)
                .HasForeignKey(fk => fk.IdSpectacle)
                .OnDelete(DeleteBehavior.Cascade);

            // Spectacle - Scene : One to Many
            builder.HasMany(sc => sc.Scenes)
                .WithOne(sp => sp.Spectacle)
                .HasForeignKey(fk => fk.IdSpectacle)
                .OnDelete(DeleteBehavior.Cascade);

            // Spectacle - SpectacleFixture : One to Many
            builder.HasMany(sf => sf.SpectacleFixtures)
                .WithOne(sp => sp.Spectacle)
                .HasForeignKey(fk => fk.IdSpectacle)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
