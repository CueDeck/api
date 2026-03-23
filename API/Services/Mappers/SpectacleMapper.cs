using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using DTO;
using Entities;
using Model;


namespace RegieMaster.Services.Mappers
{
    public static class SpectacleMapper
    {
        public static SpectacleDto ToDto(SpectacleEntity entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            return ToDto(ToModel(entity));
        }

        public static SpectacleEntity ToEntity(SpectacleDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return ToEntity(ToModel(dto));
        }

        public static SpectacleDto ToDto(SpectacleModel model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            var dto = new SpectacleDto
            {
                Id = model.Id,
                Name = model.Name,
                Elements = new Collection<ElementDto>()
            };

            if (model.SceneModels?.Count > 0)
            {
                foreach (var scene in model.SceneModels)
                {
                    dto.Elements.Add(SceneMapper.ToDto(scene));
                }
            }

            if (model.SequenceModels?.Count > 0)
            {
                foreach (var sequence in model.SequenceModels)
                {
                    dto.Elements.Add(SequenceMapper.ToDto(sequence));
                }
            }

            if (model.SpectacleFixtureModels?.Count > 0)
            {
                foreach (var fixture in model.SpectacleFixtureModels)
                {
                    dto.Elements.Add(SpectacleFixtureMapper.ToDto(fixture));
                }
            }

            return dto;
        }

        public static SpectacleEntity ToEntity(SpectacleModel model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            return new SpectacleEntity
            {
                Id = model.Id,
                Name = model.Name,
                Scenes = (model.SceneModels ?? Enumerable.Empty<SceneModel>())
                    .Select(scene => SceneMapper.ToEntity(EnsureSceneSpectacle(scene, model.Id)))
                    .ToList(),
                SpectacleFixtures = (model.SpectacleFixtureModels ?? Enumerable.Empty<SpectacleFixtureModel>())
                    .Select(fixture => SpectacleFixtureMapper.ToEntity(EnsureSpectacleFixture(fixture, model.Id)))
                    .ToList(),
                SequenceSpectacles = (model.SequenceModels ?? Enumerable.Empty<SequenceModel>())
                    .Select((sequence, index) => new SequenceSpectacleEntity
                    {
                        Id = 0,
                        IdSpectacle = model.Id,
                        IdSequence = sequence.Id,
                        Place = index + 1,
                        Spectacle = null!,
                        Sequence = null!
                    })
                    .ToList(),
                Users = (model.UserModels ?? Enumerable.Empty<UserModel>())
                    .Select(UserMapper.ToEntity)
                    .ToList()
            };
        }

        public static SpectacleModel ToModel(SpectacleEntity entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            return new SpectacleModel(entity.Id, entity.Name)
            {
                SceneModels = entity.Scenes?.Select(SceneMapper.ToModel).ToHashSet()
                    ?? new HashSet<SceneModel>(),
                SequenceModels = entity.SequenceSpectacles?
                    .Where(ss => ss.Sequence != null)
                    .Select(ss => SequenceMapper.ToModel(ss.Sequence))
                    .ToHashSet()
                    ?? new HashSet<SequenceModel>(),
                SpectacleFixtureModels = entity.SpectacleFixtures?.Select(SpectacleFixtureMapper.ToModel).ToHashSet()
                    ?? new HashSet<SpectacleFixtureModel>(),
                UserModels = entity.Users?.Select(UserMapper.ToModel).ToHashSet()
                    ?? new HashSet<UserModel>()
            };
        }

        public static SpectacleModel ToModel(SpectacleDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var model = new SpectacleModel(dto.Id, dto.Name);

            model.SceneModels = dto.Elements?.OfType<SceneDto>()
                .Select(scene => SceneMapper.ToModel(scene, model.Id))
                .ToHashSet()
                ?? new HashSet<SceneModel>();

            model.SequenceModels = dto.Elements?.OfType<SequenceDto>()
                .Select(sequence => SequenceMapper.ToModel(sequence, model.Id))
                .ToHashSet()
                ?? new HashSet<SequenceModel>();

            model.SpectacleFixtureModels = dto.Elements?.OfType<FixtureDto>()
                .Select(fixture => SpectacleFixtureMapper.FromDto(fixture, model.Id))
                .ToHashSet()
                ?? new HashSet<SpectacleFixtureModel>();

            return model;
        }

        private static SceneModel EnsureSceneSpectacle(SceneModel scene, long spectacleId)
        {
            if (scene.IdSpectacle == spectacleId)
            {
                return scene;
            }

            var attached = new SceneModel(
                scene.Id,
                scene.Name,
                scene.Time,
                scene.FadeIn,
                scene.FadeOut,
                scene.Intensity,
                scene.Date,
                spectacleId)
            {
                ChannelModels = scene.ChannelModels,
                SpectacleFixtureModels = scene.SpectacleFixtureModels,
                SequenceModels = scene.SequenceModels,
                SpectacleModels = scene.SpectacleModels
            };

            return attached;
        }

        private static SpectacleFixtureModel EnsureSpectacleFixture(SpectacleFixtureModel fixture, long spectacleId)
        {
            if (fixture.IdSpectacle == spectacleId)
            {
                return fixture;
            }

            var adjusted = new SpectacleFixtureModel(
                fixture.Id,
                fixture.Address,
                spectacleId,
                fixture.IdMode)
            {
                ModeModels = fixture.ModeModels,
                SceneModels = fixture.SceneModels,
                SpectacleModels = fixture.SpectacleModels
            };

            return adjusted;
        }
    }
}
