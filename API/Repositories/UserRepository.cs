using ContextLib;
using Entities;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;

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
            return Find(u => u.UserName!.Contains(nickname), index, count);
        }
    }
}
