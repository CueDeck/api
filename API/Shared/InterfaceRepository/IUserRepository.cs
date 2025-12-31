using Entities;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.InterfaceRepository
{
    public interface IUserRepository : IGenericRepository<UserEntity>
    {
        Task<PagingResult<UserEntity>> GetAllUsers(
            UserOrderingCriteria criterium = UserOrderingCriteria.None,
            int index = 0,
            int count = 10);

        Task<PagingResult<UserEntity>> GetUsersByName(
            string username,
            UserOrderingCriteria criterium = UserOrderingCriteria.None,
            int index = 0,
            int count = 10);
    }
}
