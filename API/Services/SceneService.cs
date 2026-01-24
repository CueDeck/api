using DTO;
using Entities;
using Microsoft.EntityFrameworkCore.Storage;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Shared;
using System.Runtime.Loader;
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

        public async Task<bool> UpdateChannels(long sceneId, IEnumerable<ChannelUpdateConfigDto> configs)
        {
            List<(long, int)> tupleConfig = [];
            foreach(var conf in configs)
            {
                tupleConfig.Add((conf.ChannelId, conf.Value));
            }
            var result = await _unitOfWork.Scenes.UpdateChannels(
                sceneId,
                tupleConfig);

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

        public async Task<SceneDetailDto?> GetDetail(long id)
        {
            var result = await _unitOfWork.Scenes.GetByIdWithConfigurationsAsync(id);
            var scene = result.Scene;
            var configurations = result.Configurations;
            var channels = result.Channels;

            if (scene == null) return null;

            var channelById = (channels ?? Enumerable.Empty<ChannelEntity>())
                .ToDictionary(ch => ch.Id, ch => ch);

            var channelsDto = (configurations ?? Enumerable.Empty<ConfigurationEntity>())
                .OrderBy(conf => channelById.TryGetValue(conf.IdChannel, out var ch0) ? (ch0.Mode?.Fixture?.Id ?? long.MaxValue) : long.MaxValue)
                .ThenBy(conf => channelById.TryGetValue(conf.IdChannel, out var ch1) ? ch1.NumChannel : int.MaxValue)
                .Select(conf =>
                {
                    channelById.TryGetValue(conf.IdChannel, out var ch);
                    int address = 0;
                    if (ch != null && scene.SpectacleFixtures != null)
                    {
                        var sf = scene.SpectacleFixtures.FirstOrDefault(sff => sff.IdMode == ch.IdMode);
                        if (sf != null)
                            address = sf.Address;
                    }
                    return new SceneDetailChannelDto
                    {
                        Value = conf.Value,
                        ChannelId = conf.IdChannel,
                        ChannelType = ch != null ? ch.Type.ToString() : string.Empty,
                        NumChannel = ch?.NumChannel ?? 0,
                        ModeName = ch?.Mode?.Name ?? string.Empty,
                        FixtureName = ch?.Mode?.Fixture?.Name ?? string.Empty,
                        Address = address,
                        IsTechnical = ch?.IsTechnical ?? false
                    };
                })
                .ToList();

            return new SceneDetailDto
            {
                SceneId = scene.Id,
                Name = scene.Name,
                Channels = channelsDto
            };
        }

        public async Task<bool> RunScene(long sceneId)
        {
            var exists = await _unitOfWork.Scenes.GetById(sceneId);
            return exists != null;
        }
    }
}