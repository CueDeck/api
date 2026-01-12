using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: Id
    public class SpectacleFixtureEntity
    {
        public long Id { get; set; }

        public int Address { get; set; }

        //Foreign Keys
        public long IdSpectacle { get; set; }

        public long IdMode { get; set; }

        // Navigation Properties
        public SpectacleEntity Spectacle { get; set; } = null!;

        public ModeEntity Mode { get; set; } = null!;

        public ICollection<SceneEntity> Scenes { get; set; } = [];

        public ICollection<ChannelEntity> Channels { get; set; } = [];
    }
}
