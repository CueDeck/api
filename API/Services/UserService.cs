using DTO;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using UnitOfWork;
using Shared;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly IRegieMasterUnitOfWork _unitOfWork;

        public UserService(IRegieMasterUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagingResult<UserDto>> GetAll(long id, int index, int count)
        {
            var entities = await _unitOfWork.Users.GetAll(null!, index, count);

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
            var entity = await _unitOfWork.Users.GetById(id);
            return entity == null ? null : UserMapper.ToDto(entity);
        }

        public async Task<UserDto?> Insert(long? id, UserDto input)
        {
            var entity = UserMapper.ToEntity(input);
            var inserted = await _unitOfWork.Users.Insert(entity);

            if (inserted != null)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            return inserted == null ? null : UserMapper.ToDto(inserted);
        }

        public async Task<UserDto?> Update(long id, UserDto input)
        {
            var entity = UserMapper.ToEntity(input);
            var updated = await _unitOfWork.Users.Update(id, entity);

            if (updated != null)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            return updated == null ? null : UserMapper.ToDto(updated);
        }

        public async Task<bool> Delete(long id)
        {
            var result = await _unitOfWork.Users.Delete(id);

            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            return result;
        }

        public async Task<UserDto?> GetByEmail(string email)
        {
            var result = await _unitOfWork.Users.Find(u => u.Email == email, 0, 1);
            var firstUser = result.Items.FirstOrDefault();
            return firstUser != null ? UserMapper.ToDto(firstUser) : null;
        }
    }
}