using DTO;
using Entities;

namespace RegieMaster.Services.Mappers
{
    public static class ChannelMapper
    {
        public static ChannelDto ToDto(ChannelEntity entity)
        {
            if (entity == null) return null!;
            return new ChannelDto
            {
                Id = entity.Id,
                Value = entity.NumChannel,
                ChannelType = entity.Type.ToString(),
                IsTechnical = entity.IsTechnical
            };
        }

        public static ChannelEntity ToEntity(ChannelDto dto)
        {
            if (dto == null) return null!;
            return new ChannelEntity
            {
                Id = dto.Id,
                NumChannel = dto.Value,
                Type = Enum.TryParse<ChannelType>(dto.ChannelType, out var t) ? t : ChannelType.GENERIC,
                IsTechnical = dto.IsTechnical
            };
        }
    }
}