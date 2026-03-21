using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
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
        
        [ExcludeFromCodeCoverage]
        public SpectacleModel()
        {
            
        }
        
        [ExcludeFromCodeCoverage]
        public SpectacleModel(long id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("name cannot be null or whitespace");
            }
            Id = id;
            Name = name;
        }
    }
}
