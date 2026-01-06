using DTO;
using Entities;
using System.Linq;

namespace RegieMaster.Services.Mappers
{
    public static class SceneMapper
    {
        public static SceneDto ToDto(SceneEntity entity)
        {
            if (entity == null) return null!;
            var dto = new SceneDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Intensity = entity.Intensity,
                FadeIn = entity.FadeIn,
                FadeOut = entity.FadeOut,
                Date = entity.Date
            };

            if (entity.Channels != null)
                foreach (var c in entity.Channels)
                    dto.Elements.Add(ChannelMapper.ToDto(c));

            if (entity.SpectacleFixtures != null)
                foreach (var sf in entity.SpectacleFixtures)
                    dto.Elements.Add(new FixtureDto
                    {
                        Id = sf.Mode.Id,
                        Name = sf.Mode.Name
                    });

            return dto;
        }


        public static SceneEntity ToEntity(SceneDto dto)
        {
            if (dto == null) return null!;
            return new SceneEntity
            {
                Id = dto.Id,
                Name = dto.Name,
                Intensity = dto.Intensity,
                FadeIn = dto.FadeIn,
                FadeOut = dto.FadeOut,
                Channels = dto.Elements.OfType<ChannelDto>().Select(ChannelMapper.ToEntity).ToList()
            };            
        }
    }
}
