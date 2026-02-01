using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: Id
    public class UserEntity : IdentityUser<long>
    {
        /// <summary>
        /// Gets or sets a value indicating whether the user has administrative privileges.
        /// </summary>
        public bool IsAdmin { get; set; }

        /// <summary>
        /// Gets or sets the nickname of the user.
        /// </summary>
        public string? NickName { get; set; } = string.Empty;

        // Navigation property
        public ICollection<FixtureEntity> Fixtures { get; set; } = [];

        public ICollection<SpectacleEntity> Spectacles { get; set; } = [];
    }
}
