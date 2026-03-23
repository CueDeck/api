using AutoMapper;
using DTO;
using DTO.Auth;
using Entities;
using Microsoft.AspNetCore.Identity;
using Model;
using RegieMaster.Services.Interfaces;
using RegieMaster.Services.Mappers;
using Shared;
using UnitOfWork;

namespace RegieMaster.Services
{
    public class UserService(IRegieMasterUnitOfWork unitOfWork, UserManager<UserEntity> userManager, IMapper mapper)
        : IUserService
    {
        public async Task<PagingResult<UserDto>> GetAll(long id, int index = 0, int count = 10)
        {
            var entities = await unitOfWork.Users.GetAll(null!, index, count);
            
            var models = mapper.Map<IEnumerable<UserModel>>(entities.Items);
            var dtos   = mapper.Map<IEnumerable<UserDto>>(models);
            
            return new PagingResult<UserDto>
            {
                TotalCount = entities.TotalCount,
                PageIndex = entities.PageIndex,
                CountPerPage = entities.CountPerPage,
                Items = dtos
            };
        }

        public async Task<UserDto?> GetById(long id)
        {
            var entity = await unitOfWork.Users.GetById(id);
            if (entity == null) return null;

            var model = mapper.Map<UserModel>(entity);
            return mapper.Map<UserDto>(model);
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
                return mapper.Map<UserDto>(user);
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
            
            var model = mapper.Map<UserModel>(input);
            mapper.Map(model, user);

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded) return null;

            var updatedModel = mapper.Map<UserModel>(user);
            return mapper.Map<UserDto>(updatedModel);
        }

        public async Task<bool> Delete(long id)
        {
            var result = await unitOfWork.Users.Delete(id);
            if (result)
                await unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<UserDto?> GetByEmail(string email)
        {
            var result = await unitOfWork.Users.Find(u => u.Email == email, 0, 1);
            var firstUser = result.Items.FirstOrDefault();
            if (firstUser == null) return null;

            var model = mapper.Map<UserModel>(firstUser);
            return mapper.Map<UserDto>(model);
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