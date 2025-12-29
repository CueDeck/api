using DTO;

namespace Dto.Tests
{
    public class ChannelTests
    {
        [Fact]
        public void ChannelTypeProperty_ReturnsEmptyString_ByDefault()
        {
            var channelDto = new ChannelDto();
            Assert.Equal(string.Empty, channelDto.ChannelType);
        }
    }
}
