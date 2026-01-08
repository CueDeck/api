using DTO;
using Entities;
using Model;


namespace RegieMaster.Services.Mappers
{
    public static class ModeMapper
    {
        public static ModeDto ToDto(ModeEntity entity)
        {
            if (entity == null) return null!;
            return ToDto(ToModel(entity));
        }

        public static ModeEntity ToEntity(ModeDto dto)
        {
            if (dto == null) return null!;
            return ToEntity(ToModel(dto));
        }

        public static ModeDto ToDto(ModeModel model)
        {
            if (model == null) return null!;
            var dto = new ModeDto
            {
                Id = model.Id,
                Name = model.Name
            };

            if (model.ChannelModels?.Count > 0)
            {
                foreach (var channel in model.ChannelModels)
                {
                    dto.Elements.Add(ChannelMapper.ToDto(channel));
                }
            }

            return dto;
        }

        public static ModeEntity ToEntity(ModeModel model)
        {
            if (model == null) return null!;
            return new ModeEntity
            {
                Id = model.Id,
                Name = model.Name,
                IdFixture = model.IdFixture,
                Channels = (model.ChannelModels ?? Enumerable.Empty<ChannelModel>())
                    .Select(ChannelMapper.ToEntity)
                    .ToList()
            };
        }

        public static ModeModel ToModel(ModeEntity entity)
        {
            if (entity == null) return null!;
            var mode = new ModeModel(entity.Id, entity.Name, entity.IdFixture)
            {
                ChannelModels = entity.Channels?.Select(ChannelMapper.ToModel).ToHashSet()
                    ?? new HashSet<ChannelModel>()
            };

            if (entity.Fixture != null)
            {
                mode.FixtureModels = new HashSet<FixtureModel>
                {
                    new FixtureModel(
                        entity.Fixture.Id,
                        entity.Fixture.Name,
                        entity.Fixture.Manufacturer,
                        entity.Fixture.Reference)
                };
            }

            return mode;
        }

        public static ModeModel ToModel(ModeDto dto)
        {
            if (dto == null) return null!;
            return new ModeModel(dto.Id, dto.Name, idFixture: 0)
            {
                ChannelModels = dto.Elements?.OfType<ChannelDto>().Select(ChannelMapper.ToModel).ToHashSet()
                    ?? new HashSet<ChannelModel>()
            };
        }
    }
}
