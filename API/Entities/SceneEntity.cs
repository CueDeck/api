using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    // Primary Key: Id
    public class SceneEntity
    {
        public long Id { get; set; }

        public required string Name { get; set; }

        public int Time { get; set; }

        public int FadeIn { get; set; }

        public int FadeOut { get; set; }

        public int Intensity { get; set; }

        public DateTime Date { get; set; }

        //Foreign Keys
        public long IdSpectacle { get; set; }

        // Navigation Properties
        public SpectacleEntity Spectacle { get; set; } = null!;

        public ICollection<SequenceSceneEntity> SequenceScenes { get; set; } = [];

        public ICollection<SpectacleFixtureEntity> SpectacleFixtures { get; set; } = [];

        public ICollection<ChannelEntity> Channels { get; set; } = [];
    }
}
