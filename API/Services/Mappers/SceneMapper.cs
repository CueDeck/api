using DTO;
using Entities;
using Model;

namespace RegieMaster.Services.Mappers
{
    public static class SceneMapper
    {
        public static SceneDto ToDto(SceneEntity entity)
        {
            if (entity == null) return null!;
            return ToDto(ToModel(entity));
        }

        public static SceneEntity ToEntity(SceneDto dto)
        {
            if (dto == null) return null!;
            return ToEntity(ToModel(dto));
        }

        public static SceneDto ToDto(SceneModel model)
        {
            if (model == null) return null!;
            var dto = new SceneDto
            {
                Id = model.Id,
                Name = model.Name,
                Time = model.Time,
                FadeIn = model.FadeIn,
                FadeOut = model.FadeOut,
                Intensity = model.Intensity,
                Date = model.Date.ToDateTime(TimeOnly.MinValue)
            };

            if (model.ChannelModels?.Count > 0)
            {
                foreach (var channel in model.ChannelModels)
                {
                    dto.Elements.Add(ChannelMapper.ToDto(channel));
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

        public static SceneEntity ToEntity(SceneModel model)
        {
            if (model == null) return null!;
            return new SceneEntity
            {
                Id = model.Id,
                Name = model.Name,
                Time = model.Time,
                FadeIn = model.FadeIn,
                FadeOut = model.FadeOut,
                Intensity = model.Intensity,
                Date = model.Date.ToDateTime(TimeOnly.MinValue),
                IdSpectacle = model.IdSpectacle,
                Channels = (model.ChannelModels ?? Enumerable.Empty<ChannelModel>())
                    .Select(ChannelMapper.ToEntity)
                    .ToList(),
                SpectacleFixtures = (model.SpectacleFixtureModels ?? Enumerable.Empty<SpectacleFixtureModel>())
                    .Select(SpectacleFixtureMapper.ToEntity)
                    .ToList(),
                Spectacle = null!
            };
        }

        public static SceneModel ToModel(SceneEntity entity)
        {
            if (entity == null) return null!;
            return new SceneModel(
                entity.Id,
                entity.Name,
                entity.Time,
                entity.FadeIn,
                entity.FadeOut,
                entity.Intensity,
                DateOnly.FromDateTime(entity.Date),
                entity.IdSpectacle)
            {
                ChannelModels = entity.Channels?.Select(ChannelMapper.ToModel).ToHashSet()
                    ?? new HashSet<ChannelModel>(),
                SpectacleFixtureModels = entity.SpectacleFixtures?.Select(SpectacleFixtureMapper.ToModel).ToHashSet()
                    ?? new HashSet<SpectacleFixtureModel>()
            };
        }

        public static SceneModel ToModel(SceneDto dto, long idSpectacle = 0)
        {
            if (dto == null) return null!;
            return new SceneModel(
                dto.Id,
                dto.Name,
                dto.Time,
                dto.FadeIn,
                dto.FadeOut,
                dto.Intensity,
                DateOnly.FromDateTime(dto.Date),
                idSpectacle)
            {
                ChannelModels = dto.Elements?.OfType<ChannelDto>().Select(ChannelMapper.ToModel).ToHashSet()
                    ?? new HashSet<ChannelModel>(),
                SpectacleFixtureModels = dto.Elements?.OfType<FixtureDto>().Select(f => SpectacleFixtureMapper.FromDto(f, idSpectacle)).ToHashSet()
                    ?? new HashSet<SpectacleFixtureModel>()
            };
        }
    }
}
