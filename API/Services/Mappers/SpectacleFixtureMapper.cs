using DTO;
using Entities;
using Model;

namespace RegieMaster.Services.Mappers
{
    public static class SpectacleFixtureMapper
    {
        public static SpectacleFixtureModel ToModel(SpectacleFixtureEntity entity)
        {
            if (entity == null) return null!;
            return new SpectacleFixtureModel(entity.Id, entity.Address, entity.IdSpectacle, entity.IdMode)
            {
                ModeModels = entity.Mode != null
                    ? new HashSet<ModeModel> { ModeMapper.ToModel(entity.Mode) }
                    : new HashSet<ModeModel>()
            };
        }

        public static SpectacleFixtureEntity ToEntity(SpectacleFixtureModel model)
        {
            if (model == null) return null!;
            var idMode = model.IdMode;
            if (idMode == 0)
            {
                var firstMode = model.ModeModels?.FirstOrDefault();
                if (firstMode != null)
                {
                    idMode = firstMode.Id;
                }
            }

            return new SpectacleFixtureEntity
            {
                Id = model.Id,
                Address = model.Address,
                IdSpectacle = model.IdSpectacle,
                IdMode = idMode,
                Spectacle = null!,
                Mode = null!
            };
        }

        public static FixtureDto ToDto(SpectacleFixtureModel model)
        {
            if (model == null) return null!;
            var mode = model.ModeModels?.FirstOrDefault();
            var fixtureInfo = mode?.FixtureModels?.FirstOrDefault();

            var dto = new FixtureDto
            {
                Id = mode?.Id ?? model.IdMode,
                Name = mode?.Name ?? string.Empty,
                Manufacturer = fixtureInfo?.Manufacturer ?? string.Empty,
                Reference = fixtureInfo?.Reference ?? string.Empty,
                Address = model.Address
            };

            if (mode != null)
            {
                dto.Elements.Add(ModeMapper.ToDto(mode));
            }

            return dto;
        }

        public static SpectacleFixtureModel FromDto(FixtureDto dto, long idSpectacle = 0)
        {
            if (dto == null) return null!;
            return new SpectacleFixtureModel(dto.Id, dto.Address, idSpectacle, dto.Id)
            {
                ModeModels = dto.Elements?.OfType<ModeDto>().Select(ModeMapper.ToModel).ToHashSet()
                    ?? new HashSet<ModeModel>()
            };
        }
    }
}
