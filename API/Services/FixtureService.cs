using DTO;
using Microsoft.IdentityModel.Tokens;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Repositories.Interfaces;
using Shared;

namespace RegieMaster.Services
{
    /// <summary>
    /// Provides CRUD operations and additional business logic for managing <see cref="FixtureDto"/> objects.
    /// </summary>
    public class FixtureService : IFixtureService
    {
        private readonly IFixtureRepository _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="FixtureService"/> class with the specified repository.
        /// </summary>
        /// <param name="repository">The fixture repository used for data access operations.</param>
        public FixtureService(IFixtureRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagingResult<FixtureDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var entities = await _repository.GetAll(f => f.Users!.Any(u => u.Id == id) || f.Users.IsNullOrEmpty(), index, count);
            return new PagingResult<FixtureDto>
            {
                TotalCount = entities.TotalCount,
                PageIndex = entities.PageIndex,
                CountPerPage = entities.CountPerPage,
                Items = entities.Items.Select(FixtureMapper.ToDto)
            };
        }

        public async Task<FixtureDto?> GetById(long id)
        {
            var entity = await _repository.GetById(id);
            return entity == null ? null : FixtureMapper.ToDto(entity);
        }

        public async Task<FixtureDto?> Insert(FixtureDto input)
        {
            var entity = FixtureMapper.ToEntity(input);
            //var entity = new Entities.FixtureEntity { Name = input.Name, Manufacturer = input.Manufacturer, Reference = input.Reference, Users = [] };
            await _repository.Insert(entity);
            return FixtureMapper.ToDto(entity);
        }

        public async Task<FixtureDto?> Update(long id, FixtureDto input)
        {
            var entity = FixtureMapper.ToEntity(input);
            await _repository.Update(id, entity);
            return FixtureMapper.ToDto(entity);
        }

        public async Task<bool> Delete(long id)
        {
            return await _repository.Delete(id);
        }

        /// <summary>
        /// Retrieves all modes registered for a specific fixture.
        /// </summary>
        /// <param name="fixtureId">The ID of the fixture.</param>
        /// <returns>A list of <see cref="ModeDto"/> objects for the fixture.</returns>
        public async Task<IEnumerable<ModeDto>> GetModesForFixture(long fixtureId)
        {
            var modes = await _repository.GetAllModes(fixtureId);
            return modes.Select(ModeMapper.ToDto).ToList();
        }

        /// <summary>
        /// Gets the total number of fixtures in the system.
        /// </summary>
        /// <returns>The total fixture count.</returns>
        public async Task<int> GetCount()
        {
            return await _repository.GetCount();
        }

        /// <summary>
        /// Gets all fixtures used in a specific spectacle.
        /// </summary>
        /// <param name="spectacleId">The ID of the spectacle.</param>
        /// <returns>A list of <see cref="FixtureDto"/> objects used in the spectacle.</returns>
        public async Task<IEnumerable<FixtureDto>> GetFixturesBySpectacle(long spectacleId)
        {
            var fixtures = await _repository.GetFixturesBySpectacle(spectacleId);
            return fixtures.Select(FixtureMapper.ToDto).ToList();
        }

        /// <summary>
        /// Gets all fixtures used in a specific scene.
        /// </summary>
        /// <param name="sceneId">The ID of the scene.</param>
        /// <returns>A list of <see cref="FixtureDto"/> objects used in the scene.</returns>
        public async Task<IEnumerable<FixtureDto>> GetFixturesByScene(long sceneId)
        {
            var fixtures = await _repository.GetFixturesByScene(sceneId);
            return fixtures.Select(FixtureMapper.ToDto).ToList();
        }

        /// <summary>
        /// Retrieves all fixtures that are not used in a specific spectacle or scene.
        /// </summary>
        /// <param name="spectacleId">Optional spectacle ID to exclude used fixtures.</param>
        /// <param name="sceneId">Optional scene ID to exclude used fixtures.</param>
        /// <returns>A list of unused <see cref="FixtureDto"/> objects.</returns>
        public async Task<IEnumerable<FixtureDto>> GetUnusedFixtures(long? spectacleId = null, long? sceneId = null)
        {
            var fixtures = await _repository.GetUnusedFixtures(spectacleId, sceneId);
            return fixtures.Select(FixtureMapper.ToDto).ToList();
        }
    }
}