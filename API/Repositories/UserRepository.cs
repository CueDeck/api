using ContextLib;
using Entities;
using Repositories.Interfaces;
using Shared;
using Shared.OrderingCriteria;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Repositories
{
    public class UserRepository
    : GenericRepository<UserEntity>, IUserRepository
    {
        [ExcludeFromCodeCoverage]
        public UserRepository(RegieMasterDbContext context)
            : base(context)
        {
        }

        public Task<PagingResult<UserEntity>> GetAllUsers(
            Expression<Func<UserEntity, bool>> predicate,
            UserOrderingCriteria criterium = UserOrderingCriteria.None,
            int index = 0,
            int count = 10)
        {
            return GetAll(predicate, index, count);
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
