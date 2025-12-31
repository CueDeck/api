using ContextLib;
using Entities;
using Shared;
using Shared.InterfaceRepository;
using Shared.OrderingCriteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class UserRepository
    : GenericRepository<UserEntity>, IUserRepository
    {
        public UserRepository(RegieMasterContext context)
            : base(context)
        {
        }

        public Task<PagingResult<UserEntity>> GetAllUsers(
            UserOrderingCriteria criterium = UserOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(index, count);
        }

        public Task<PagingResult<UserEntity>> GetUsersByName(
            string nickname,
            UserOrderingCriteria criterium = UserOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return Find(u => u.Nickname.Contains(nickname), index, count);
        }
    }
}
