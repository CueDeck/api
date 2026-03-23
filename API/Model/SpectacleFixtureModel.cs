using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SpectacleFixtureModel
    {
        public long Id { get; private init; }

        public int Address { get; set; }

        public long IdSpectacle { get; private init; }

        public long IdMode { get; private init; }

        // HashSet
        public HashSet<SpectacleModel> SpectacleModels { get; set; } = new HashSet<SpectacleModel>();

        public HashSet<ModeModel> ModeModels { get; set; } = new HashSet<ModeModel>();

        public HashSet<SceneModel> SceneModels { get; set; } = new HashSet<SceneModel>();

        [ExcludeFromCodeCoverage]
        public SpectacleFixtureModel() {}
        
        [ExcludeFromCodeCoverage]
        public SpectacleFixtureModel(long id, int address, long idSpectacle, long idMode)
        {
            if (address < 0 || address > 511)
            {
                throw new ArgumentException("address value out of range");
            }
            Id = id;
            Address = address;
            IdSpectacle = idSpectacle;
            IdMode = idMode;
        }
    }
}
