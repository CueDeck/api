using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RegieMaster_API.Model;

namespace RegieMaster_API
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            Database.EnsureCreated(); // ensure DB is created at initialization
        }

        static PasswordHasher<User> hasher = new();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            string ROLE_ADMIN_ID = Guid.NewGuid().ToString();
            string ROLE_USER_ID = Guid.NewGuid().ToString();

            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = ROLE_ADMIN_ID, Name = "ADMIN", NormalizedName = "ADMIN", ConcurrencyStamp = ROLE_ADMIN_ID },
                new IdentityRole { Id = ROLE_USER_ID, Name = "USER", NormalizedName = "USER", ConcurrencyStamp = ROLE_USER_ID }
            );

            // Temp user admin
            string ADMIN_ID = Guid.NewGuid().ToString();
            string ADMIN_EMAIL = "world.overlord@gmail.com";
            string ADMIN_PASSWORD = "Pw1234$";
            string ADMIN_NICKNAME = "WorldOverLord";

            var alias = CreateUser(ADMIN_ID, ADMIN_EMAIL, ADMIN_PASSWORD, ADMIN_NICKNAME);

            builder.Entity<User>().HasData(alias); // Add the user to the DB

            // Add the admin role
            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string> { RoleId = ROLE_ADMIN_ID, UserId = alias.Id }
            );
        }

        User CreateUser(string id, string email, string password, string nickName)
        {
            User user = new()
            {
                Id = id,
                Email = email,
                EmailConfirmed = true,
                UserName = email,
                NormalizedEmail = email.ToUpper(),
                NormalizedUserName = email.ToUpper(),
                Nickname = nickName
            };
            user.PasswordHash = hasher.HashPassword(user, password);
            return user;
        }

    }
}
