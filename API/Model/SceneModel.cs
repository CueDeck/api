using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SceneModel
    {
        public long Id { get; private init; }

        public string Name { get; set; }

        public int Time { get; set; }

        public int FadeIn { get; set; }

        public int FadeOut { get; set; }

        public int Intensity { get; set; }

        public DateOnly Date { get; set; }

        public long IdSpectacle { get; private init; }

        // HashSet
        public HashSet<SpectacleModel> SpectacleModels { get; set; } = new HashSet<SpectacleModel>();

        public HashSet<SequenceModel> SequenceModels { get; set; } = new HashSet<SequenceModel>();

        public HashSet<SpectacleFixtureModel> SpectacleFixtureModels { get; set; } = new HashSet<SpectacleFixtureModel>();

        public HashSet<ChannelModel> ChannelModels { get; set; } = new HashSet<ChannelModel>();

        public SceneModel(long id, string name, int time, int fadeIn, int fadeOut, int intensity, DateOnly date, long idSpectacle)
        {
            Id = id;
            Name = name;
            Time = time;
            FadeIn = fadeIn;
            FadeOut = fadeOut;
            Intensity = intensity;
            Date = date;
            IdSpectacle = idSpectacle;
        }
    }
}
