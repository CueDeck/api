using DTO;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Repositories.Interfaces;
using Shared;

namespace RegieMaster.Services
{
    public class SceneService : ISceneService
    {
        private readonly ISceneRepository _repository;

        public SceneService(ISceneRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagingResult<SceneDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var result = await _repository.GetAll(s => s.Spectacle.Id == id, index, count);
            return new PagingResult<SceneDto>
            {
                TotalCount = result.TotalCount,
                PageIndex = result.PageIndex,
                CountPerPage = result.CountPerPage,
                Items = result.Items.Select(SceneMapper.ToDto)
            };
        }

        public async Task<SceneDto?> GetById(long id)
        {
            var entity = await _repository.GetById(id);
            return entity == null ? null : SceneMapper.ToDto(entity);
        }

        public async Task<SceneDto?> Insert(SceneDto input)
        {
            var entity = SceneMapper.ToEntity(input);
            await _repository.Insert(entity);
            return SceneMapper.ToDto(entity);
        }

        public async Task<SceneDto?> Update(long id, SceneDto input)
        {
            var entity = SceneMapper.ToEntity(input);
            await _repository.Update(id, entity);
            return SceneMapper.ToDto(entity);
        }

        public Task<bool> Delete(long id)
            => _repository.Delete(id);

        public Task<bool> AddFixtureToScene(long sceneId, long fixtureId, long modeId)
            => _repository.AddFixture(sceneId, fixtureId, modeId);

        public Task<bool> RemoveFixtureFromScene(long sceneId, long fixtureId)
            => _repository.RemoveFixture(sceneId, fixtureId);

        public Task<bool> UpdateChannels(long sceneId, IEnumerable<ChannelDto> channels)
            => _repository.UpdateChannels(
                sceneId,
                channels.Select(ChannelMapper.ToEntity)
            );
    }
}