using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContextLib.Configuration
{
    public class FixtureConfiguration : IEntityTypeConfiguration<FixtureEntity>
    {
        public void Configure(EntityTypeBuilder<FixtureEntity> builder)
        {
            // Fixture - Mode : One to Many
            builder.HasMany(m => m.Modes)
                .WithOne(f => f.Fixture)
                .HasForeignKey(fk => fk.IdFixture)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
