using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContextLib.Configuration
{
    public class JoinEntityConfiguration :
        IEntityTypeConfiguration<UserFixtureEntity>,
        IEntityTypeConfiguration<UserSpectacleEntity>,
        IEntityTypeConfiguration<SequenceSceneEntity>,
        IEntityTypeConfiguration<SceneSpectacleFixtureEntity>,
        IEntityTypeConfiguration<ConfigurationEntity>,
        IEntityTypeConfiguration<SpectacleFixtureConfigurationEntity>
    {
        public void Configure(EntityTypeBuilder<UserFixtureEntity> builder)
        {
            builder.HasKey(x => new { x.IdUser, x.IdFixture });
            builder.HasOne<UserEntity>().WithMany().HasForeignKey(x => x.IdUser).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne<FixtureEntity>().WithMany().HasForeignKey(x => x.IdFixture).OnDelete(DeleteBehavior.NoAction);
        }

        public void Configure(EntityTypeBuilder<UserSpectacleEntity> builder)
        {
            builder.HasKey(x => new { x.IdUser, x.IdSpectacle });
            builder.HasOne<UserEntity>().WithMany().HasForeignKey(x => x.IdUser).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne<SpectacleEntity>().WithMany().HasForeignKey(x => x.IdSpectacle).OnDelete(DeleteBehavior.NoAction);
        }

        public void Configure(EntityTypeBuilder<SequenceSceneEntity> builder)
        {
            builder.HasKey(x => new { x.Id });
            builder.HasOne<SequenceEntity>().WithMany().HasForeignKey(x => x.IdSequence).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne<SceneEntity>().WithMany().HasForeignKey(x => x.IdScene).OnDelete(DeleteBehavior.NoAction);
        }

        public void Configure(EntityTypeBuilder<SceneSpectacleFixtureEntity> builder)
        {
            builder.HasKey(x => new { x.IdScene, x.IdSpectacleFixture });
            builder.HasOne<SceneEntity>().WithMany().HasForeignKey(x => x.IdScene).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne<SpectacleFixtureEntity>().WithMany().HasForeignKey(x => x.IdSpectacleFixture).OnDelete(DeleteBehavior.NoAction);
        }

        public void Configure(EntityTypeBuilder<ConfigurationEntity> builder)
        {
            builder.HasKey(x => new { x.IdScene, x.IdChannel });
            builder.HasOne<SceneEntity>().WithMany().HasForeignKey(x => x.IdScene).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne<ChannelEntity>().WithMany().HasForeignKey(x => x.IdChannel).OnDelete(DeleteBehavior.NoAction);
        }

        public void Configure(EntityTypeBuilder<SpectacleFixtureConfigurationEntity> builder)
        {
            builder.HasKey(x => new { x.IdSpectacleFixture, x.IdChannel });
            builder.HasOne<SpectacleFixtureEntity>().WithMany().HasForeignKey(x => x.IdSpectacleFixture).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne<ChannelEntity>().WithMany().HasForeignKey(x => x.IdChannel).OnDelete(DeleteBehavior.NoAction);
        }
    }
}