using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ModeModel
    {
        public long Id { get; private init; }

        public string Name { get; set; }

        public long IdFixture { get; private init; }

        // HashSet
        public HashSet<FixtureModel> FixtureModels { get; set; } = new HashSet<FixtureModel>();

        public HashSet<SpectacleFixtureModel> SpectacleFixtureModels { get; set; } = new HashSet<SpectacleFixtureModel>();

        public HashSet<ChannelModel> ChannelModels { get; set; } = new HashSet<ChannelModel>();

        [ExcludeFromCodeCoverage]
        public ModeModel(){}
        
        [ExcludeFromCodeCoverage]
        public ModeModel(long id, string name, long idFixture)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                    throw new ArgumentException("name cannot be null or whitespace");
            }

            Id = id;
            Name = name;
            IdFixture = idFixture;
        }
    }
}
