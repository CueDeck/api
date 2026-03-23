using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SequenceModel
    {
        public long Id { get; private init; }

        public string Name { get; set; }

        public DateOnly DateCreation { get; set; }

        public DateOnly DateLastModification { get; set; }

        public long IdSpectacle { get; private init; }

        // HashSet
        public HashSet<SpectacleModel> SpectacleModels { get; set; } = new HashSet<SpectacleModel>();

        public HashSet<SceneModel> SceneModels { get; set; } = new HashSet<SceneModel>();
        
        [ExcludeFromCodeCoverage]
        public SequenceModel(){}
        
        [ExcludeFromCodeCoverage]
        public SequenceModel(long id, string name, DateOnly dateCreation, DateOnly dateLastModification, long idSpectacle)
        {
            if (dateLastModification < dateCreation || string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("invalid values");
            }

            Id = id;
            Name = name;
            DateCreation = dateCreation;
            DateLastModification = dateLastModification;
            IdSpectacle = idSpectacle;
        }
    }
}
