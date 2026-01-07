using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: Id
    public class SpectacleEntity
    {
        public long Id { get; set; }

        public required string Name { get; set; }

        //Navigation Properties
        public required ICollection<UserEntity> Users { get; set; }

        public ICollection<SequenceEntity>? Sequences { get; set; }

        public ICollection<SceneEntity>? Scenes { get; set; }

        public ICollection<SpectacleFixtureEntity>? SpectacleFixtures { get; set; }
    }
}
