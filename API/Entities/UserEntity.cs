using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: Id
    public class UserEntity
    {
        public long Id { get; set; }

        public string Email { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public bool IsAdmin { get; set; }

        // Navigation property
        public ICollection<FixtureEntity> Fixtures { get; set; }

        public ICollection<SpectacleEntity> Spectacles { get; set; }
    }
}
