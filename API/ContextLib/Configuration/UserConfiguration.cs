using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContextLib.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            // User - Fixture : Many to Many
            builder.HasMany(f => f.Fixtures)
                .WithMany(u => u.Users)
                .UsingEntity<UserFixtureEntity>(
                    us => us.HasOne<FixtureEntity>().WithMany().HasForeignKey(fk => fk.IdFixture).OnDelete(DeleteBehavior.Cascade),
                    us => us.HasOne<UserEntity>().WithMany().HasForeignKey(fk => fk.IdUser).OnDelete(DeleteBehavior.Cascade)
                    );

            // User - Spectacle : Many to Many
            builder.HasMany(s => s.Spectacles)
                .WithMany(u => u.Users)
                .UsingEntity<UserSpectacleEntity>(
                    us => us.HasOne<SpectacleEntity>().WithMany().HasForeignKey(fk => fk.IdSpectacle).OnDelete(DeleteBehavior.Cascade),
                    us => us.HasOne<UserEntity>().WithMany().HasForeignKey(fk => fk.IdUser).OnDelete(DeleteBehavior.Cascade)
                    );
        }
    }
}
