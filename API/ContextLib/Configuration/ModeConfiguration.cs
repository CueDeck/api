using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace ContextLib.Configuration
{
    public class ModeConfiguration : IEntityTypeConfiguration<ModeEntity>
    {
        public void Configure(EntityTypeBuilder<ModeEntity> builder)
        {
            // Mode - SpectacleFixture : One to Many
            builder.HasMany(sf => sf.SpectacleFixtures)
                .WithOne(m => m.Mode)
                .HasForeignKey(fk => fk.IdMode)
                .OnDelete(DeleteBehavior.Cascade);

            // Mode - Channel : One to Many
            builder.HasMany(c => c.Channels)
                .WithOne(m => m.Mode)
                .HasForeignKey(fk => fk.IdMode)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
