using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContextLib.Configuration
{
    public class JoinEntityConfiguration : IEntityTypeConfiguration<UserFixtureEntity>,
    IEntityTypeConfiguration<UserSpectacleEntity>,
    IEntityTypeConfiguration<SequenceSceneEntity>,
    IEntityTypeConfiguration<SceneSpectacleFixtureEntity>,
    IEntityTypeConfiguration<ConfigurationEntity>
    {
        public void Configure(EntityTypeBuilder<UserFixtureEntity> builder)
        => builder.HasKey(x => new { x.IdUser, x.IdFixture });

        public void Configure(EntityTypeBuilder<UserSpectacleEntity> builder)
            => builder.HasKey(x => new { x.IdUser, x.IdSpectacle });

        public void Configure(EntityTypeBuilder<SequenceSceneEntity> builder)
            => builder.HasKey(x => new { x.IdSequence, x.IdScene });

        public void Configure(EntityTypeBuilder<SceneSpectacleFixtureEntity> builder)
            => builder.HasKey(x => new { x.IdScene, x.IdSpectacleFixture });

        public void Configure(EntityTypeBuilder<ConfigurationEntity> builder)
            => builder.HasKey(x => new { x.IdScene, x.IdChannel });
    }
}
