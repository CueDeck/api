using System.Diagnostics.CodeAnalysis;

namespace Entities
{
    // Primary Key: (IdSpectacleFixture, IdScene)
    public class SceneSpectacleFixtureEntity
    {
        //Foreign Keys
        [ExcludeFromCodeCoverage]
        public long IdSpectacleFixture { get; set; }
        [ExcludeFromCodeCoverage]
        public long IdScene { get; set; }
    }
}
