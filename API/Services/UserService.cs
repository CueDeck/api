using DTO;
using Entities;
using Microsoft.AspNetCore.Identity;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Shared;
using UnitOfWork;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly IRegieMasterUnitOfWork _unitOfWork;
        private readonly UserManager<UserEntity> _userManager;


        public UserService(IRegieMasterUnitOfWork unitOfWork, UserManager<UserEntity> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<PagingResult<UserDto>> GetAll(long id, int index = 0, int count = 10)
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
            var user = new UserEntity
            {
                UserName = input.UserName,
                Email = input.Email,
                IsAdmin = input.IsAdmin,
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, "Pw0000!");

            if (result.Succeeded)
            {
                return UserMapper.ToDto(user);
            }
            foreach (var error in result.Errors)
            {
                Console.WriteLine($"Erreur Création : {error.Description}");
            }

            return null;
        }

        public async Task<UserDto?> Update(long id, UserDto input)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                Console.WriteLine($"[DEBUG] Utilisateur avec l'ID {id} non trouvé.");
                return null;
            }

            user.UserName = input.UserName;
            user.Email = input.Email;
            user.IsAdmin = input.IsAdmin;

            var result = await _userManager.UpdateAsync(user);

            return UserMapper.ToDto(user);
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

        public async Task AddServer(string email, string url)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if ( user == null )
            {
                Console.WriteLine($"[DEBUG] Utilisateur avec l'email {email} non trouvé.");
                throw new KeyNotFoundException($"Utilisateur avec l'email {email} non trouvé.");
            }
            user.UrlServer = url;
            await _userManager.UpdateAsync(user);
        }
    }
}