namespace Entities
{
    // Primary Key: Id
    public class ModeEntity
    {
        public long Id { get; set; }
        public required string Name { get; set; }

        //Foreign Keys
        public long IdFixture { get; set; }

        //Navigation Properties
        public FixtureEntity Fixture { get; set; } = null!;

        public ICollection<SpectacleFixtureEntity> SpectacleFixtures { get; set; } = [];

        public ICollection<ChannelEntity> Channels { get; set; } = [];
    }
}
