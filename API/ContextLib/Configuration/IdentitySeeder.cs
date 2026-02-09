using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Entities;
using System.Diagnostics.CodeAnalysis;

namespace ContextLib.Configuration
{
    public static class IdentitySeeder
    {
        [ExcludeFromCodeCoverage]
        public static void SeedDefaultUsersAndRoles(this ModelBuilder modelBuilder)
        {
            // Roles
            const long ROLE_ADMIN_ID = 1;
            const long ROLE_USER_ID = 2;

            modelBuilder.Entity<IdentityRole<long>>().HasData(
                new IdentityRole<long> { Id = ROLE_ADMIN_ID, Name = "ADMIN", NormalizedName = "ADMIN" },
                new IdentityRole<long> { Id = ROLE_USER_ID, Name = "USER", NormalizedName = "USER" }
            );

            // Precomputed password hashes
            const string ADMIN_PASSWORD_HASH = "AQAAAAIAAYagAAAAEOpcO5CMdDrUbpmtGp+Lx0EnxDlxDArI4e2UM83rkHjFF3yp+beTcqi4MgaYbyNvdg==";
            const string USER_PASSWORD_HASH = "AQAAAAIAAYagAAAAEBZWsqGvLGPOR97bO+2dKws7z83b6zCCXQ1+A7ne0muPuXMeWZOAtKOXXep19W2DYg==";

            // Users
            var admin = CreateUser(1, "world.overlord@gmail.com", "WorldOverLord", ADMIN_PASSWORD_HASH);
            var user = CreateUser(2, "user.test@gmail.com", "UserTest", USER_PASSWORD_HASH);

            modelBuilder.Entity<UserEntity>().HasData(admin);

            modelBuilder.Entity<UserEntity>().HasData(user);

            // UserRoles
            modelBuilder.Entity<IdentityUserRole<long>>().HasData(
                new IdentityUserRole<long> { RoleId = ROLE_ADMIN_ID, UserId = admin.Id },
                new IdentityUserRole<long> { RoleId = ROLE_USER_ID, UserId = user.Id }
            );
        }

        [ExcludeFromCodeCoverage]
        private static UserEntity CreateUser(long id, string email, string nickname, string passwordHash)
        {
            return new UserEntity
            {
                Id = id,
                Email = email,
                EmailConfirmed = true,
                UserName = nickname,
                NormalizedEmail = email.ToUpper(),
                NormalizedUserName = email.ToUpper(),
                PasswordHash = passwordHash,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };
        }
    }
}