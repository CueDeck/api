using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SpectacleModel
    {
        public long Id { get; private init; }

        public string Name { get; set; }

        // HashSet
        public HashSet<UserModel> UserModels { get; set; } = new HashSet<UserModel>();

        public HashSet<SequenceModel> SequenceModels { get; set; } = new HashSet<SequenceModel>();

        public HashSet<SceneModel> SceneModels { get; set; } = new HashSet<SceneModel>();

        public HashSet<SpectacleFixtureModel> SpectacleFixtureModels { get; set; } = new HashSet<SpectacleFixtureModel>();

        public SpectacleModel(long id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
