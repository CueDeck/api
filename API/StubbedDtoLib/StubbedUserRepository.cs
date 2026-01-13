using Entities;
using Repositories.Interfaces;
using Shared;
using System.Linq.Expressions;

namespace StubbedLib
{
    public class StubbedUserRepository : IUserRepository
    {
        private readonly List<UserEntity> _users =
        [
            new UserEntity { Id = 1, Email = "admin@example.com", UserName = "admin", IsAdmin = true },
            new UserEntity { Id = 2, Email = "user@example.com", UserName = "tech", IsAdmin = false }
        ];

        private int _lastId = 2;

        public Task<PagingResult<UserEntity>> GetAll(Expression<Func<UserEntity, bool>> predicate, int index, int count)
        {
            if(predicate is null)
            {
                var users = _users.Skip(index * count).Take(count);
                return Task.FromResult(new PagingResult<UserEntity>
                {
                    TotalCount = _users.Count,
                    PageIndex = index,
                    CountPerPage = count,
                    Items = users
                });
            }
            return Find(predicate, index, count);
            /*var page = _users.Skip(index * count).Take(count);
            var result = new PagingResult<UserEntity>
            {
                TotalCount = _users.Count,
                PageIndex = index,
                CountPerPage = count,
                Items = page
            };
            return Task.FromResult(result);*/
        }

        public Task<UserEntity?> GetById(long id)
        {
            var user = _users.SingleOrDefault(u => u.Id == id);
            return Task.FromResult(user);
        }

        public Task<PagingResult<UserEntity>> Find(Expression<Func<UserEntity, bool>> predicate, int index = 0, int count = 10)
        {
            var items = _users.AsQueryable().Where(predicate);
            var page = items.Skip(index * count).Take(count);
            return Task.FromResult(new PagingResult<UserEntity>
            {
                TotalCount = items.Count(),
                CountPerPage = count,
                PageIndex = index,
                Items = page
            });
        }

        public Task<UserEntity?> Insert(UserEntity t)
        {
            t.Id = ++_lastId;
            _users.Add(t);
            return Task.FromResult(t);
        }

        public Task<UserEntity?> Update(long id, UserEntity t)
        {
            var user = _users.SingleOrDefault(u => u.Id == (long)id);
            if (user == null) return Task.FromResult<UserEntity?>(null);

            user.UserName = t.UserName;
            user.Email = t.Email;
            user.IsAdmin = t.IsAdmin;
            user.PasswordHash = t.PasswordHash;

            return Task.FromResult(user);
        }

        public Task<bool> Delete(long id)
        {
            var user = _users.SingleOrDefault(u => u.Id == id);
            if (user == null) return Task.FromResult(false);

            _users.Remove(user);
            return Task.FromResult(true);
        }

        public Task<UserEntity?> GetByEmail(string email)
        {
            var user = _users.SingleOrDefault(u => u.Email == email);
            return Task.FromResult(user);
        }
    }
}