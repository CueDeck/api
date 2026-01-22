using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace ContextLib.Configuration
{
    public class SequenceConfiguration : IEntityTypeConfiguration<SequenceEntity>
    {
        public void Configure(EntityTypeBuilder<SequenceEntity> builder)
        {
            // Sequence - SequenceScene : Many to One
            builder.HasMany(s => s.SequenceScenes)
                .WithOne(sq => sq.Sequence)
                .HasForeignKey(fk => fk.IdSequence);

            // Sequence - SequenceSpectacle : Many to One
            builder.HasMany(ssp => ssp.SequenceSpectacles)
                .WithOne(sq => sq.Sequence)
                .HasForeignKey(fk => fk.IdSequence)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
