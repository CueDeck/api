using DTO;
using Entities;
using Model;

namespace RegieMaster.Services.Mappers
{
    public static class UserMapper
    {
        public static UserDto ToDto(UserEntity entity)
        {
            if (entity == null) return null!;
            return ToDto(ToModel(entity));
        }

        public static UserEntity ToEntity(UserDto dto)
        {
            if (dto == null) return null!;
            return ToEntity(ToModel(dto));
        }

        public static UserDto ToDto(UserModel model)
        {
            if (model == null) return null!;
            var dto = new UserDto
            {
                Id = model.Id,
                Email = model.Email,
                UserName = model.Username,
                IsAdmin = model.IsAdmin,
                Url = model.Url
            };

            if (model.FixtureModels?.Count > 0)
            {
                foreach (var fixture in model.FixtureModels)
                {
                    dto.ElementDtos.Add(FixtureMapper.ToDto(fixture));
                }
            }

            return dto;
        }

        public static UserEntity ToEntity(UserModel model)
        {
            if (model == null) return null!;
            return new UserEntity
            {
                Id = model.Id,
                Email = model.Email,
                NormalizedEmail = model.Email?.ToUpperInvariant(),
                UserName = model.Username,
                NormalizedUserName = model.Username?.ToUpperInvariant(),
                IsAdmin = model.IsAdmin,
                UrlServer = model.Url,
            };
        }

        public static UserModel ToModel(UserEntity entity)
        {
            if (entity == null) return null!;
            return new UserModel(
                entity.Id,
                entity.Email!,
                entity.UserName!,
                entity.PasswordHash!,
                entity.IsAdmin,
                entity.UrlServer)
            {
                FixtureModels = entity.Fixtures?.Select(FixtureMapper.ToModel).ToHashSet()
                    ?? new HashSet<FixtureModel>()
            };
        }

        public static UserModel ToModel(UserDto dto)
        {
            if (dto == null) return null!;
            return new UserModel(
                dto.Id,
                dto.Email,
                dto.UserName ?? string.Empty,
                string.Empty,
                dto.IsAdmin,
                dto.Url)
            {
                FixtureModels = dto.ElementDtos?.OfType<FixtureDto>().Select(FixtureMapper.ToModel).ToHashSet()
                    ?? new HashSet<FixtureModel>()
            };
        }
    }
}