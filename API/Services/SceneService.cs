using AutoMapper;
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
    public class SceneService(IRegieMasterUnitOfWork unitOfWork, IMapper mapper) : ISceneService
    {
        public async Task<PagingResult<SceneDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var result = await unitOfWork.Scenes.GetAll(
                s => s.Spectacle.Id == id,
                index,
                count);

            return new PagingResult<SceneDto>
            {
                TotalCount = result.TotalCount,
                PageIndex = result.PageIndex,
                CountPerPage = result.CountPerPage,
                Items = mapper.Map<IEnumerable<SceneDto>>(result.Items)
            };
        }

        public async Task<SceneDto?> GetById(long id)
        {
            var entity = await unitOfWork.Scenes.GetById(id);
            return entity == null ? null : mapper.Map<SceneDto>(entity);
        }

        public async Task<SceneDto?> Insert(long? id, SceneDto input)
        {
            var entity = mapper.Map<SceneEntity>(input);

            // Forcer la date en UTC si non spécifiée
            if (entity.Date.Kind == DateTimeKind.Unspecified)
                entity.Date = DateTime.SpecifyKind(entity.Date, DateTimeKind.Utc);

            if (id.HasValue)
            {
                var spectacle = await unitOfWork.Spectacles.GetById(id.Value);
                if (spectacle == null) return null;

                entity.IdSpectacle = spectacle.Id;
                spectacle.Scenes ??= new List<SceneEntity>();
                entity.Spectacle = spectacle;
                spectacle.Scenes.Add(entity);
            }

            await unitOfWork.Scenes.Insert(entity);
            var saved = await unitOfWork.SaveChangesAsync();
            if (saved <= 0) return null;

            return mapper.Map<SceneDto>(entity);
        }

        public async Task<SceneDto?> Update(long id, SceneDto input)
        {
            var existing = await unitOfWork.Scenes.GetById(id);
            if (existing == null) return null;

            // Apply changes from DTO directly to the existing tracked entity
            mapper.Map(input, existing);

            if (existing.Date.Kind == DateTimeKind.Unspecified)
                existing.Date = DateTime.SpecifyKind(existing.Date, DateTimeKind.Utc);

            await unitOfWork.Scenes.Update(id, existing);
            await unitOfWork.SaveChangesAsync();

            return mapper.Map<SceneDto>(existing);
        }

        public async Task<bool> Delete(long id)
        {
            var result = await unitOfWork.Scenes.Delete(id);
            if (result)
            {
                await unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<bool> AddFixtureToScene(long sceneId, long fixtureId, long modeId)
        {
            var result = await unitOfWork.Scenes.AddFixture(sceneId, fixtureId, modeId);
            if (result)
            {
                await unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<bool> RemoveFixtureFromScene(long sceneId, long fixtureId)
        {
            var result = await unitOfWork.Scenes.RemoveFixture(sceneId, fixtureId);
            if (result)
            {
                await unitOfWork.SaveChangesAsync();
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
            var result = await unitOfWork.Scenes.UpdateChannels(
                sceneId,
                tupleConfig);

            if (result)
            {
                await unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<int> GetCountBySpectacle(long spectacleId)
        {
            return await unitOfWork.Scenes.GetCountBySpectacle(spectacleId);
        }

        public async Task<PagingResult<SequenceSceneDto>> GetBySequence(long sequenceId, int index = 0, int count = 10)
        {
            var result = await unitOfWork.Scenes.GetScenesBySequence(sequenceId, index, count);

            var items = result.Items
                .Select(t => new SequenceSceneDto
                {
                    IdSequenceScene = t.IdSequenceScene,
                    Scene = mapper.Map<SceneDto>(t.Scene)
                });

            return new PagingResult<SequenceSceneDto>(items, result.TotalCount, result.PageIndex, result.CountPerPage);
        }

        public async Task<SceneDetailDto?> GetDetail(long id)
        {
            var result = await unitOfWork.Scenes.GetByIdWithConfigurationsAsync(id);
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

                    if (scene.SpectacleFixtures != null && scene.SpectacleFixtures.Count != 0)
                    {
                        // Utiliser systématiquement l'IdSpectacleFixture fourni par la configuration (déterministe)
                        SpectacleFixtureEntity? sf = null;
                        if (conf.IdSpectacleFixture > 0)
                        {
                            sf = scene.SpectacleFixtures.FirstOrDefault(sff => sff.Id == conf.IdSpectacleFixture);
                            address = sf.Address;
                        }
                        
                        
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
    }
}