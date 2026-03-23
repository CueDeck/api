using DTO;
using DTO.Auth;
using Shared;

namespace RegieMaster.Services.Interfaces
{
    public interface IUserService : IGenericService<UserDto, UserDto>
    {
        Task AddServer(string email, string url);
        Task<(bool Success, IEnumerable<string>? Errors)> UpdateUserInfo(long userId, UpdateUserInfoDto dto);
    }
}
