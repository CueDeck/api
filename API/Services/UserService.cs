using DTO;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Repositories.Interfaces;
using Shared;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagingResult<UserDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var entities = await _repository.GetAll(null!, index, count);
            return new PagingResult<UserDto>
            {
                TotalCount = entities.TotalCount,
                PageIndex = entities.PageIndex,
                CountPerPage = entities.CountPerPage,
                Items = entities.Items.Select(UserMapper.ToDto)
            };
        }

        public async Task<UserDto?> GetById(long id)
        {
            var entity = await _repository.GetById(id);
            return entity == null ? null : UserMapper.ToDto(entity);
        }

        public async Task<UserDto?> Insert(UserDto input)
        {
            var entity = UserMapper.ToEntity(input);
            var inserted = await _repository.Insert(entity);
            return inserted == null ? null : UserMapper.ToDto(inserted);
        }

        public async Task<UserDto?> Update(long id, UserDto input)
        {
            var entity = UserMapper.ToEntity(input);
            var updated = await _repository.Update(id, entity);
            return updated == null ? null : UserMapper.ToDto(updated);
        }

        public async Task<bool> Delete(long id)
        {
            return await _repository.Delete(id);
        }

        public async Task<UserDto?> GetByEmail(string email)
        {
            var result = await _repository.Find(u => u.Email == email, 0, 1);
            return result.Items.FirstOrDefault() != null ? UserMapper.ToDto(result.Items.First()) : null;
        }
    }
}