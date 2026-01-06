using ContextLib;
using Entities;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;

namespace Repositories
{
    public class FixtureRepository
    : GenericRepository<FixtureEntity>, IFixtureRepository
    {
        public FixtureRepository(RegieMasterContext context)
            : base(context)
        {
        }

        public Task<PagingResult<FixtureEntity>> GetAllFixtures(
            FixtureOrderingCriteria criterium = FixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(index, count);
        }

        public Task<List<ModeEntity>> GetAllModes(long fixtureId)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetCount()
        {
            throw new NotImplementedException();
        }

        public Task<PagingResult<FixtureEntity>> GetFixturesByName(
            string name,
            FixtureOrderingCriteria criterium = FixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(f => f.Name.Contains(name), index, count);
        }

        public Task<List<FixtureEntity>> GetFixturesByScene(long sceneId)
        {
            throw new NotImplementedException();
        }

        public Task<List<FixtureEntity>> GetFixturesBySpectacle(long spectacleId)
        {
            throw new NotImplementedException();
        }

        public Task<PagingResult<FixtureEntity>> GetFixturesByUser(
            int userId,
            FixtureOrderingCriteria criterium = FixtureOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(f => f.Users.Any(u => u.Id == userId), index, count);
        }

        public Task<List<FixtureEntity>> GetUnusedFixtures(long? spectacleId = null, long? sceneId = null)
        {
            throw new NotImplementedException();
        }
    }
}
