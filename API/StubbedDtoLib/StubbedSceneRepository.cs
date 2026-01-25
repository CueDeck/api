using Entities;
using Repositories.Interfaces;
using Shared;
using System.Linq.Expressions;

namespace StubbedLib
{
    public class StubbedSceneRepository : ISceneRepository
    {
        private readonly List<SceneEntity> _scenes =
        [
            new SceneEntity
            {
                Id = 1,
                Name = "Opening Scene",
                Intensity = 100,
                FadeIn = 2,
                FadeOut = 2,
                Channels = [],
                SpectacleFixtures = []
            }
        ];

        public Task<PagingResult<SceneEntity>> GetAll(Expression<Func<SceneEntity, bool>> predicate, int index = 0, int count = 10)
        {
            var items = _scenes.Skip(index * count).Take(count);
            return Task.FromResult(new PagingResult<SceneEntity>
            {
                TotalCount = _scenes.Count,
                PageIndex = index,
                CountPerPage = count,
                Items = items
            });
        }

        public Task<SceneEntity?> GetById(long id)
            => Task.FromResult(_scenes.SingleOrDefault(s => s.Id == id));

        public Task<PagingResult<SceneEntity>> Find(Expression<Func<SceneEntity, bool>> predicate, int index = 0, int count = 10)
        {
            var query = _scenes.AsQueryable().Where(predicate);
            return Task.FromResult(new PagingResult<SceneEntity>
            {
                TotalCount = query.Count(),
                PageIndex = index,
                CountPerPage = count,
                Items = query.Skip(index * count).Take(count)
            });
        }

        public Task<SceneEntity?> Insert(SceneEntity entity)
        {
            entity.Id = _scenes.Max(s => s.Id) + 1;
            _scenes.Add(entity);
            return Task.FromResult(entity);
        }

        public Task<SceneEntity?> Update(long id, SceneEntity entity)
        {
            var existing = _scenes.SingleOrDefault(s => s.Id == id);
            if (existing == null) return Task.FromResult<SceneEntity?>(null);

            existing.Name = entity.Name;
            existing.Intensity = entity.Intensity;
            existing.FadeIn = entity.FadeIn;
            existing.FadeOut = entity.FadeOut;

            return Task.FromResult(existing);
        }

        public Task<bool> Delete(long id)
        {
            var scene = _scenes.SingleOrDefault(s => s.Id == id);
            if (scene == null) return Task.FromResult(false);

            _scenes.Remove(scene);
            return Task.FromResult(true);
        }

        // 🔹 EXTRA METHODS

        public Task<bool> AddFixture(long sceneId, long fixtureId, long modeId)
        {
            var scene = _scenes.SingleOrDefault(s => s.Id == sceneId);
            if (scene == null) return Task.FromResult(false);

            scene.SpectacleFixtures.Add(new SpectacleFixtureEntity
            {
                // IdScene = sceneId,
                Id = fixtureId,
                IdMode = modeId
            });

            return Task.FromResult(true);
        }

        public Task<bool> RemoveFixture(long sceneId, long fixtureId)
        {
            var scene = _scenes.SingleOrDefault(s => s.Id == sceneId);
            if (scene == null) return Task.FromResult(false);

            var sf = scene.SpectacleFixtures
                .FirstOrDefault(x => x.Id == fixtureId);

            if (sf == null) return Task.FromResult(false);

            scene.SpectacleFixtures.Remove(sf);
            return Task.FromResult(true);
        }

        public Task<bool> UpdateChannels(long sceneId, IEnumerable<(long, int)> channels)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<SceneEntity>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<SceneEntity?> GetByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<SceneEntity> AddAsync(long spectacleId, string name, int time, int fadeIn, int fadeOut, int intensity, DateTime date)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(long id, string name, int time, int fadeIn, int fadeOut, int intensity, DateTime date)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetCountBySpectacle(long spectacleId)
        {
            throw new NotImplementedException();
        }

        public Task<PagingResult<SceneEntity>> GetScenesBySequence(long sequenceId, int index = 0, int count = 10)
        {
            throw new NotImplementedException();
        }

        public Task<(SceneEntity? Scene, List<ConfigurationEntity> Configurations, List<ChannelEntity> Channels)> GetByIdWithConfigurationsAsync(long id)
        {
            throw new NotImplementedException();
        }

        Task<PagingResult<(long IdSequenceScene, SceneEntity Scene)>> ISceneRepository.GetScenesBySequence(long sequenceId, int index, int count)
        {
            throw new NotImplementedException();
        }
    }
}
