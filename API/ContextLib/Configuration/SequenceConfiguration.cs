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
            // Sequence - Scene : Many to Many
            builder.HasMany(s => s.Scenes)
                .WithMany(sq => sq.Sequences)
                .UsingEntity<SequenceSceneEntity>(
                    ss => ss.HasOne<SceneEntity>()
                            .WithMany()
                            .HasForeignKey(fk => fk.IdScene)
                            .OnDelete(DeleteBehavior.Restrict),
                    ss => ss.HasOne<SequenceEntity>()
                            .WithMany()
                            .HasForeignKey(fk => fk.IdSequence)
                            .OnDelete(DeleteBehavior.Restrict)
                );
        }
    }
}
