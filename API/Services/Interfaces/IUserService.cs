using DTO;
using Shared;

namespace RegieMaster.Services.Interfaces
{
    public interface IUserService : IGenericService<UserDto, UserDto>
    {
        Task AddServer(string email, string url);
    }
}
