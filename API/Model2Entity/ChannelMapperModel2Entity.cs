using Entities;
using Model;


namespace Model2Entity
{
    public class ChannelMapperModel2Entity
    {
        public Dictionary<ChannelModel, ChannelEntity> mapper = new Dictionary<ChannelModel, ChannelEntity>();

        /// <summary>
        /// Clears all entries from the <c>mapper</c> dictionary.
        /// </summary>
        public void ClenarMapper()
        {
            mapper.Clear();
        }

        /// <summary>
        /// Converts a <see cref="ChannelEntity"/> instance into a corresponding <see cref="ChannelModel"/> instance.
        /// </summary>
        public ChannelModel ToModel(ChannelEntity channelEntity)
        {
            ChannelModel channelModel;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Value == channelEntity);
            if (!existingMapping.Equals(default(KeyValuePair<ChannelModel, ChannelEntity>)))
            {
                channelModel = existingMapping.Key;
                channelModel.IdFixture = channelEntity.FixtureId;
                channelModel.NumChannel = channelEntity.NumChannel;
                channelModel.Value = channelEntity.Value;
                channelModel.Type = Enum.Parse<Model.ChannelType>(channelEntity.Type.ToString());
                channelModel.IsTechnical = channelEntity.IsTechnical;
            }
            else
            {
                channelModel = new ChannelModel
                {
                    IdFixture = channelEntity.FixtureId,
                    NumChannel = channelEntity.NumChannel,
                    Value = channelEntity.Value,
                    Type = Enum.Parse<Model.ChannelType>(channelEntity.Type.ToString()),
                    IsTechnical = channelEntity.IsTechnical
                };
                mapper.Add(channelModel, channelEntity);
            }

            return channelModel;
        }

        /// <summary>
        /// Converts a <see cref="ChannelModel"/> instance into a corresponding <see cref="ChannelEntity"/> instance.
        /// </summary>
        public ChannelEntity ToEntity(ChannelModel channelModel)
        {
            ChannelEntity channelEntity;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Key == channelModel);
            if (!existingMapping.Equals(default(KeyValuePair<ChannelModel, ChannelEntity>)))
            {
                channelEntity = existingMapping.Value;
                channelEntity.FixtureId = channelModel.IdFixture;
                channelEntity.NumChannel = channelModel.NumChannel;
                channelEntity.Value = channelModel.Value;
                channelEntity.Type = Enum.Parse<Entities.ChannelType>(channelModel.Type.ToString());
                channelEntity.IsTechnical = channelModel.IsTechnical;
                
            }
            else
            {
                channelEntity = new ChannelEntity
                {
                    FixtureId = channelModel.IdFixture,
                    NumChannel = channelModel.NumChannel,
                    Value = channelModel.Value,
                    Type = Enum.Parse<Entities.ChannelType>(channelModel.Type.ToString()),
                    IsTechnical = channelModel.IsTechnical
                };
                mapper.Add(channelModel, channelEntity);
                
            }
            return channelEntity;
        }

    }
}
