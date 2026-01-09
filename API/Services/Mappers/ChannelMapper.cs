using DTO;
using Entities;
using Model;

namespace RegieMaster.Services.Mappers
{
    public static class ChannelMapper
    {
        public static ChannelDto ToDto(ChannelEntity entity)
        {
            if (entity == null) return null!;
            return ToDto(ToModel(entity));
        }

        public static ChannelEntity ToEntity(ChannelDto dto)
        {
            if (dto == null) return null!;
            return ToEntity(ToModel(dto));
        }

        public static ChannelDto ToDto(ChannelModel model)
        {
            if (model == null) return null!;
            return new ChannelDto
            {
                Id = model.Id,
                Value = model.NumChannel,
                ChannelType = model.Type.ToString(),
                IsTechnical = model.IsTechnical
            };
        }

        public static ChannelEntity ToEntity(ChannelModel model)
        {
            if (model == null) return null!;
            return new ChannelEntity
            {
                Id = model.Id,
                NumChannel = model.NumChannel,
                Type = MapToEntityType(model.Type),
                IsTechnical = model.IsTechnical,
                IdMode = model.IdMode
            };
        }

        public static ChannelModel ToModel(ChannelEntity entity)
        {
            if (entity == null) return null!;
            return new ChannelModel(
                entity.Id,
                MapToModelType(entity.Type),
                entity.IsTechnical,
                entity.NumChannel,
                entity.IdMode);
        }

        public static ChannelModel ToModel(ChannelDto dto)
        {
            if (dto == null) return null!;
            return new ChannelModel(
                dto.Id,
                ParseModelType(dto.ChannelType),
                dto.IsTechnical,
                dto.Value,
                idMode: 0);
        }

        private static Model.ChannelType ParseModelType(string? raw)
            => Enum.TryParse(raw, true, out Model.ChannelType parsed)
                ? parsed
                : Model.ChannelType.GENERIC;

        private static Model.ChannelType MapToModelType(Entities.ChannelType type)
            => Enum.TryParse(type.ToString(), out Model.ChannelType parsed)
                ? parsed
                : Model.ChannelType.GENERIC;

        private static Entities.ChannelType MapToEntityType(Model.ChannelType type)
            => Enum.TryParse(type.ToString(), out Entities.ChannelType parsed)
                ? parsed
                : Entities.ChannelType.GENERIC;
    }
}