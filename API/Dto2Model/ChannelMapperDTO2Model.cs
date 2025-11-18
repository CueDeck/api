using DTO;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto2Model
{
    public class ChannelMapperDTO2Model
    {
        public Dictionary<ChannelModel, ChannelDTO> mapper = new Dictionary<ChannelModel, ChannelDTO>();

        /// <summary>
        /// Clears all entries from the <c>mapper</c> dictionary.
        /// </summary>
        public void ClenarMapper()
        {
            mapper.Clear();
        }

        /// <summary>
        /// Converts a <see cref="ChannelDTO"/> instance into a corresponding <see cref="ChannelModel"/> instance.
        /// </summary>
        public ChannelModel ToModel(ChannelDTO channelDTO)
        {
            ChannelModel channelModel;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Value == channelDTO);
            if (!existingMapping.Equals(default(KeyValuePair<ChannelModel, ChannelDTO>)))
            {
                channelModel = existingMapping.Key;
                channelModel.IdFixture = channelDTO.FixtureId;
                channelModel.NumChannel = channelDTO.NumChannel;
                channelModel.Value = channelDTO.Value;
                channelModel.Type = Enum.Parse<Model.ChannelType>(channelDTO.Type.ToString());
                channelModel.IsTechnical = channelDTO.IsTechnical;
            }
            else
            {
                channelModel = new ChannelModel
                {
                    IdFixture = channelDTO.FixtureId,
                    NumChannel = channelDTO.NumChannel,
                    Value = channelDTO.Value,
                    Type = Enum.Parse<Model.ChannelType>(channelDTO.Type.ToString()),
                    IsTechnical = channelDTO.IsTechnical
                };
                mapper.Add(channelModel, channelDTO);
            }

            return channelModel;
        }

        /// <summary>
        /// Converts a <see cref="ChannelModel"/> instance into a corresponding <see cref="ChannelDTO"/> instance.
        /// </summary>
        public ChannelDTO ToDTO(ChannelModel channelModel)
        {
            ChannelDTO channelDTO;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Key == channelModel);
            if (!existingMapping.Equals(default(KeyValuePair<ChannelModel, ChannelDTO>)))
            {
                channelDTO = existingMapping.Value;
                channelDTO.NumChannel = channelModel.NumChannel;
                channelDTO.Value = channelModel.Value;
                channelDTO.Type = Enum.Parse<DTO.ChannelTypeDTO>(channelModel.Type.ToString());
                channelDTO.IsTechnical = channelModel.IsTechnical;

            }
            else
            {
                channelDTO = new ChannelDTO(channelModel.NumChannel, channelModel.Value, channelModel.IdFixture, channelModel.IsTechnical, Enum.Parse<DTO.ChannelTypeDTO>(channelModel.Type.ToString()));
                mapper.Add(channelModel, channelDTO);

            }
            return channelDTO;
        }
    }
}
