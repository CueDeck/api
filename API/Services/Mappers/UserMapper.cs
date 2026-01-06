using DTO;
using Entities;

namespace RegieMaster.Services.Mappers
{
    public static class UserMapper
    {
        public static UserDto ToDto(UserEntity entity) => new UserDto
        {
            Id = entity.Id,
            UserName = entity.UserName,
            Email = entity.Email!,
            IsAdmin = entity.IsAdmin
        };

        public static UserEntity ToEntity(UserDto dto) => new UserEntity
        {
            Id = dto.Id,
            UserName = dto.UserName,
            Email = dto.Email,
            IsAdmin = dto.IsAdmin
        };
    }
}