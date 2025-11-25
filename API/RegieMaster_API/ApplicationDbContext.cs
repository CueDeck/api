using DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace RegieMaster_API
{
    /// <summary>
    /// Context for the application database
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<UserDTO>
    {
        /// <summary>
        /// Constructor for the application DB context
        /// </summary>
        /// <param name="options"> Options for the DB context. </param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
            Database.EnsureCreated(); // ensure DB is created at initialization
        }

        static PasswordHasher<UserDTO> hasher = new();

        /// <summary>
        /// Configure the model creating
        /// </summary>
        /// <param name="builder"> A model builder used to configure the entity framework model. </param>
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

            // Temp user
            string USER_ID = Guid.NewGuid().ToString();
            string USER_EMAIL = "user.test@gmail.com";
            string USER_PASSEWORD = "Pw9874*";
            string USER_NICKNAME = "UserTest";


            var alias = CreateUser(ADMIN_ID, ADMIN_EMAIL, ADMIN_PASSWORD, ADMIN_NICKNAME);
            var userTemp = CreateUser(USER_ID, USER_EMAIL, USER_PASSEWORD, USER_NICKNAME);

            builder.Entity<UserDTO>().HasData(alias); // Add the user to the DB
            builder.Entity<UserDTO>().HasData(userTemp);

            // Add the admin role
            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string> { RoleId = ROLE_ADMIN_ID, UserId = alias.Id }
            );
            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string> { RoleId = ROLE_USER_ID, UserId = userTemp.Id }
            );
        }

        UserDTO CreateUser(string id, string email, string password, string nickName)
        {
            UserDTO user = new()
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
