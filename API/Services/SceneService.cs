using DTO;
using Entities;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Shared;
using UnitOfWork;

namespace RegieMaster.Services
{
    public class SceneService : ISceneService
    {
        private readonly IRegieMasterUnitOfWork _unitOfWork;

        public SceneService(IRegieMasterUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagingResult<SceneDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var result = await _unitOfWork.Scenes.GetAll(
                s => s.Spectacle.Id == id,
                index,
                count);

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
            var entity = await _unitOfWork.Scenes.GetById(id);
            return entity == null ? null : SceneMapper.ToDto(entity);
        }

        public async Task<SceneDto?> Insert(long? id, SceneDto input)
        {
            var entity = SceneMapper.ToEntity(input);

            // Forcer la date en UTC si non spécifiée
            if (entity.Date.Kind == DateTimeKind.Unspecified)
                entity.Date = DateTime.SpecifyKind(entity.Date, DateTimeKind.Utc);

            if (id.HasValue)
            {
                var spectacle = await _unitOfWork.Spectacles.GetById(id.Value);
                if (spectacle == null) return null;

                entity.IdSpectacle = spectacle.Id;
                spectacle.Scenes ??= new List<SceneEntity>();
                entity.Spectacle = spectacle;
                spectacle.Scenes.Add(entity);
            }

            await _unitOfWork.Scenes.Insert(entity);
            var saved = await _unitOfWork.SaveChangesAsync();
            if (saved <= 0) return null;

            return SceneMapper.ToDto(entity);
        }

        public async Task<SceneDto?> Update(long id, SceneDto input)
        {
            // Récupération de l'entité existante pour garder l'IdSpectacle
            var existing = await _unitOfWork.Scenes.GetById(id);
            if (existing == null) return null;

            input.Id = id;

            // Construire le modèle en conservant l'IdSpectacle existant
            var model = SceneMapper.ToModel(input, existing.IdSpectacle);
            var entity = SceneMapper.ToEntity(model);

            if (entity.Date.Kind == DateTimeKind.Unspecified)
                entity.Date = DateTime.SpecifyKind(entity.Date, DateTimeKind.Utc);

            await _unitOfWork.Scenes.Update(id, entity);
            await _unitOfWork.SaveChangesAsync();

            return SceneMapper.ToDto(entity);
        }

        public async Task<bool> Delete(long id)
        {
            var result = await _unitOfWork.Scenes.Delete(id);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<bool> AddFixtureToScene(long sceneId, long fixtureId, long modeId)
        {
            var result = await _unitOfWork.Scenes.AddFixture(sceneId, fixtureId, modeId);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<bool> RemoveFixtureFromScene(long sceneId, long fixtureId)
        {
            var result = await _unitOfWork.Scenes.RemoveFixture(sceneId, fixtureId);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<bool> UpdateChannels(long sceneId, IEnumerable<ChannelDto> channels)
        {
            var result = await _unitOfWork.Scenes.UpdateChannels(
                sceneId,
                channels.Select(ChannelMapper.ToEntity));

            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<int> GetCountBySpectacle(long spectacleId)
        {
            return await _unitOfWork.Scenes.GetCountBySpectacle(spectacleId);
        }

        public async Task<PagingResult<SceneDto>> GetBySequence(long sequenceId, int index = 0, int count = 10)
        {
            var result = await _unitOfWork.Scenes.GetScenesBySequence(sequenceId, index, count);

            return new PagingResult<SceneDto>
            {
                TotalCount = result.TotalCount,
                PageIndex = result.PageIndex,
                CountPerPage = result.CountPerPage,
                Items = result.Items.Select(SceneMapper.ToDto)
            };
        }

        public async Task<SceneDto?> GetDetail(long id)
        {
            var entity = await _unitOfWork.Scenes.GetByIdAsync(id);
            return entity == null ? null : SceneMapper.ToDto(entity);
        }

        public async Task<bool> RunScene(long sceneId)
        {
            var exists = await _unitOfWork.Scenes.GetById(sceneId);
            return exists != null;
        }
    }
}