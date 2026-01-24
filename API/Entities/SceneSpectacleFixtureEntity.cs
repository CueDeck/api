namespace Entities
{
    // Primary Key: (IdSpectacleFixture, IdScene)
    public class SceneSpectacleFixtureEntity
    {
        //Foreign Keys
        public long IdSpectacleFixture { get; set; }

        public long IdScene { get; set; }
    }
}
