using DTO;
using DTO.Auth;
using Entities;
using Microsoft.AspNetCore.Identity;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Shared;
using UnitOfWork;

namespace Services
{
    public class UserService(IRegieMasterUnitOfWork unitOfWork, UserManager<UserEntity> userManager)
        : IUserService
    {
        public async Task<PagingResult<UserDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var entities = await unitOfWork.Users.GetAll(null!, index, count);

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
            var entity = await unitOfWork.Users.GetById(id);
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
            var result = await userManager.CreateAsync(user, "Pw0000!");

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
            var user = await userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                Console.WriteLine($"[DEBUG] Utilisateur avec l'ID {id} non trouvé.");
                return null;
            }

            user.UserName = input.UserName;
            user.Email = input.Email;
            user.IsAdmin = input.IsAdmin;

            var result = await userManager.UpdateAsync(user);

            return UserMapper.ToDto(user);
        }

        public async Task<bool> Delete(long id)
        {
            var result = await unitOfWork.Users.Delete(id);

            if (result)
            {
                await unitOfWork.SaveChangesAsync();
            }

            return result;
        }

        public async Task<UserDto?> GetByEmail(string email)
        {
            var result = await unitOfWork.Users.Find(u => u.Email == email, 0, 1);
            var firstUser = result.Items.FirstOrDefault();
            return firstUser != null ? UserMapper.ToDto(firstUser) : null;
        }

        public async Task AddServer(string email, string url)
        {
            var user = await userManager.FindByEmailAsync(email);
            if ( user == null )
            {
                Console.WriteLine($"[DEBUG] Utilisateur avec l'email {email} non trouvé.");
                throw new KeyNotFoundException($"Utilisateur avec l'email {email} non trouvé.");
            }
            user.UrlServer = url;
            await userManager.UpdateAsync(user);
        }
        
        public async Task<(bool Success, IEnumerable<string>? Errors)> UpdateUserInfo(long id,
            UpdateUserInfoDto dto)
        {
            var user = await userManager.FindByIdAsync(id.ToString());

            if (user == null)
                return (false, ["User not found"]);

            if (!string.IsNullOrWhiteSpace(dto.UserName))
                user.UserName = dto.UserName;

            if (!string.IsNullOrWhiteSpace(dto.Email))
                user.Email = dto.Email;

            var updateResult = await userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
                return (false, updateResult.Errors.Select(e => e.Description));
            
            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                var passwordResult = await userManager.ChangePasswordAsync(
                    user,
                    dto.CurrentPassword!,
                    dto.NewPassword
                );

                if (!passwordResult.Succeeded)
                    return (false, passwordResult.Errors.Select(e => e.Description));
            }

            return (true, null);
        }
    }
}