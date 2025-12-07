using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: Id
    public class FixtureEntity
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public string Manufacturer { get; set; }

        public string Reference { get; set; }

        // Navigation property
        public ICollection<UserEntity> Users { get; set; }

        public ICollection<ModeEntity> Modes { get; set; }
    }
}
