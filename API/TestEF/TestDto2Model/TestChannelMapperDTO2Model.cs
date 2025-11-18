using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using Dto2Model;
using Model;

namespace TestEF.TestDto2Model
{
    public class TestChannelMapperDTO2Model
    {
        [Fact]
        public void TestToModel()
        {
            // Arrange
            var mapper = new ChannelMapperDTO2Model();
            var channelDTO = new ChannelDTO(2, 3, 1, false, ChannelTypeDTO.GREEN);

            // Act
            var channelModel = mapper.ToModel(channelDTO);
            // Assert
            Assert.Equal(channelDTO.FixtureId, channelModel.IdFixture);
            Assert.Equal(channelDTO.NumChannel, channelModel.NumChannel);
            Assert.Equal(channelDTO.Value, channelModel.Value);
            Assert.Equal(ChannelType.GREEN, channelModel.Type);
            Assert.Equal(channelDTO.IsTechnical, channelModel.IsTechnical);
        }
    }
}
