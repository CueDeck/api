using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: Id
    public class ChannelEntity
    {
        public long Id { get; set; }

        public ChannelType Type { get; set; }

        public bool IsTechnical { get; set; }

        public int NumChannel { get; set; }

        //Foreign Keys
        public long IdMode { get; set; }

        // Navigation Properties
        public ModeEntity Mode { get; set; } = null!;
        public ICollection<SceneEntity> Scenes { get; set; } = [];
        public ICollection<SpectacleFixtureEntity> SpectacleFixtures { get; set; } = [];
    }
}
