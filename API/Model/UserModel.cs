using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserModel
    {
        public long Id { get; private init; }

        public string Email { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public bool IsAdmin { get; set; }
        public string? Url { get; set; }

        // HashSet
        public HashSet<FixtureModel> FixtureModels { get; set; } = new HashSet<FixtureModel>();

        public HashSet<SpectacleModel> SpectacleModels { get; set; } = new HashSet<SpectacleModel>();
        
        [ExcludeFromCodeCoverage]
        public UserModel() { }
        
        [ExcludeFromCodeCoverage]
        public UserModel(long id, string email, string username, string password, bool isAdmin, string? url)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("values cannot be null or whitespace");
            }

            Id = id;
            Email = email;
            Username = username;
            Password = password;
            IsAdmin = isAdmin;
            Url = url;
        }
    }
}
