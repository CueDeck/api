using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public ChannelModel(long id, ChannelType type, bool isTechnical, int numChannel, long idMode)
        {
            Id = id;
            Type = type;
            IsTechnical = isTechnical;
            NumChannel = numChannel;
            IdMode = idMode;
        }
    }
}
