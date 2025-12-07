using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: Id
    public class SequenceEntity
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public DateOnly DateCreation { get; set; }

        public DateOnly DateLastModification { get; set; }

        //Foreign Keys
        public long IdSpectacle { get; set; }

        // Navigation Properties

        public SpectacleEntity Spectacle { get; set; }

        public ICollection<SceneEntity> Scenes { get; set; }
    }
}
