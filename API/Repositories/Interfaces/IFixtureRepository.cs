using Entities;
using Shared;

namespace Repositories.Interfaces
{
    public interface IFixtureRepository : IGenericRepository<FixtureEntity>
    {
        /// <summary>
        /// Retrieves all modes registered for a specific fixture.
        /// </summary>
        /// <param name="fixtureId">The ID of the fixture.</param>
        /// <returns>List of modes associated with the fixture.</returns>
        Task<List<ModeEntity>> GetAllModes(long fixtureId);

        /// <summary>
        /// Returns the total number of fixtures registered.
        /// </summary>
        /// <returns>Total fixture count.</returns>
        Task<int> GetCount();

        /// <summary>
        /// Gets all fixtures that are used in a specific spectacle.
        /// </summary>
        /// <param name="spectacleId">The ID of the spectacle.</param>
        /// <returns>List of fixtures used in the spectacle.</returns>
        Task<List<FixtureEntity>> GetFixturesBySpectacle(long spectacleId);

        /// <summary>
        /// Gets all fixtures that are used in a specific scene.
        /// </summary>
        /// <param name="sceneId">The ID of the scene.</param>
        /// <returns>List of fixtures used in the scene.</returns>
        Task<List<FixtureEntity>> GetFixturesByScene(long sceneId);

        /// <summary>
        /// Gets all fixtures not used in a specific spectacle or scene.
        /// </summary>
        /// <param name="spectacleId">Optional spectacle ID.</param>
        /// <param name="sceneId">Optional scene ID.</param>
        /// <returns>List of unused fixtures.</returns>
        Task<List<FixtureEntity>> GetUnusedFixtures(long? spectacleId = null, long? sceneId = null);

        Task<IEnumerable<FixtureEntity>> GetAllAsync();
        Task<FixtureEntity?> GetByIdAsync(long id);
        Task<FixtureEntity> AddAsync(string name, string manufacturer, string reference);
        Task UpdateAsync(long id, string name, string manufacturer, string reference);
        Task DeleteAsync(long id);

        Task<(SpectacleFixtureEntity Fixture, List<SpectacleFixtureConfigurationEntity> Configurations)> GetByIdWithConfigurationsAsync(long id);
    }
}
