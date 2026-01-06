using DTO;
using Entities;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace RegieMaster.Services.Mappers
{
    public static class FixtureMapper
    {
        public static FixtureDto ToDto(FixtureEntity entity)
        {
            if (entity == null) return null!;
            return new FixtureDto
            {
                Id = (int)entity.Id,
                Name = entity.Name,
                Manufacturer = entity.Manufacturer,
                Reference = entity.Reference,
                Elements = new Collection<ElementDto>(
                    entity.Modes?.Select(ToDto).Cast<ElementDto>().ToList() ?? new System.Collections.Generic.List<ElementDto>()
                )
            };
        }

        public static ModeDto ToDto(ModeEntity entity)
        {
            if (entity == null) return null!;
            return new ModeDto
            {
                Id = (int)entity.Id,
                Name = entity.Name,
                Elements = new Collection<ElementDto>(
                    entity.Channels?.Select(ToDto).Cast<ElementDto>().ToList() ?? new System.Collections.Generic.List<ElementDto>()
                )
            };
        }

        public static ChannelDto ToDto(ChannelEntity entity)
        {
            if (entity == null) return null!;
            return new ChannelDto
            {
                Id = (int)entity.Id,
                Value = entity.NumChannel,
                ChannelType = entity.Type.ToString(),
                IsTechnical = entity.IsTechnical
            };
        }

        public static FixtureEntity ToEntity(FixtureDto dto)
        {
            if (dto == null) return null!;
            return new FixtureEntity
            {
                Id = dto.Id,
                Name = dto.Name,
                Manufacturer = dto.Manufacturer,
                Reference = dto.Reference,
                Modes = dto.Elements?.OfType<ModeDto>().Select(ToEntity).ToList() ?? new System.Collections.Generic.List<ModeEntity>()
            };
        }

        public static ModeEntity ToEntity(ModeDto dto)
        {
            if (dto == null) return null!;
            return new ModeEntity
            {
                Id = dto.Id,
                Name = dto.Name,
                Channels = dto.Elements?.OfType<ChannelDto>().Select(ToEntity).ToList() ?? new System.Collections.Generic.List<ChannelEntity>()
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