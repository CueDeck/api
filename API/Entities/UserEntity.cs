using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: Id
    public class UserEntity : IdentityUser<int>
    {
        /// <summary>
        /// Gets or sets the nickname of the user.
        /// </summary>
        public string? Nickname { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user has administrative privileges.
        /// </summary>
        public bool IsAdmin { get; set; }

        /// THAT'S A SHIT TEMPORARY FIX UNTIL I FIX IT LATER (maybe)
        public string Password { get; set; }

        // Navigation property
        public ICollection<FixtureEntity> Fixtures { get; set; } = [];

        public ICollection<SpectacleEntity> Spectacles { get; set; } = [];
    }
}
