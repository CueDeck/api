using System.Diagnostics.CodeAnalysis;
using Shared;

namespace Model
{
    public class ChannelModel
    {
        public long Id { get; private init; }

        public ChannelType Type { get; set; }

        public bool IsTechnical { get; set; }

        public int NumChannel { get; set; }

        public long IdMode { get; private init; }

        // HashSet
        public HashSet<ModeModel> ModeModels { get; set; } = new HashSet<ModeModel>();

        public HashSet<SceneModel> SceneModels { get; set; } = new HashSet<SceneModel>();

        [ExcludeFromCodeCoverage]
        public ChannelModel(){}
        
        [ExcludeFromCodeCoverage]
        public ChannelModel(long id, ChannelType type, bool isTechnical, int numChannel, long idMode)
        {
            if (numChannel < 0 || numChannel > 511)
            {
                throw new ArgumentException("numChannel value out of range");
            }

            Id = id;
            Type = type;
            IsTechnical = isTechnical;
            NumChannel = numChannel;
            IdMode = idMode;
        }
    }
}
