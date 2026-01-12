using DTO;
using Entities;
using Model;

namespace RegieMaster.Services.Mappers
{
    public static class FixtureMapper
    {
        public static FixtureDto ToDto(FixtureEntity entity)
        {
            if (entity == null) return null!;
            return ToDto(ToModel(entity));
        }

        public static FixtureEntity ToEntity(FixtureDto dto)
        {
            if (dto == null) return null!;
            return ToEntity(ToModel(dto));
        }

        public static FixtureDto ToDto(FixtureModel model)
        {
            if (model == null) return null!;
            var dto = new FixtureDto
            {
                Id = model.Id,
                Name = model.Name,
                Manufacturer = model.Manufacturer,
                Reference = model.Reference,
                Address = 0
            };

            if (model.ModeModels?.Count > 0)
            {
                foreach (var mode in model.ModeModels)
                {
                    dto.Elements.Add(ModeMapper.ToDto(mode));
                }
            }

            return dto;
        }

        public static FixtureEntity ToEntity(FixtureModel model)
        {
            if (model == null) return null!;
            return new FixtureEntity
            {
                Id = model.Id,
                Name = model.Name,
                Manufacturer = model.Manufacturer,
                Reference = model.Reference,
                Modes = [.. (model.ModeModels ?? Enumerable.Empty<ModeModel>()).Select(ModeMapper.ToEntity)],
                Users = [.. (model.UserModels ?? Enumerable.Empty<UserModel>()).Select(UserMapper.ToEntity)]
            };
        }

        public static FixtureModel ToModel(FixtureEntity entity)
        {
            if (entity == null) return null!;
            var model = new FixtureModel(entity.Id, entity.Name, entity.Manufacturer, entity.Reference)
            {
                ModeModels = entity.Modes?.Select(ModeMapper.ToModel).ToHashSet()
                    ?? []
            };

            return model;
        }

        public static FixtureModel ToModel(FixtureDto dto)
        {
            if (dto == null) return null!;
            return new FixtureModel(dto.Id, dto.Name, dto.Manufacturer, dto.Reference)
            {
                ModeModels = dto.Elements?.OfType<ModeDto>().Select(ModeMapper.ToModel).ToHashSet()
                    ?? []
            };
        }
    }
}