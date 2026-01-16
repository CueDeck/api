using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;

namespace UnitTest
{
    public class ChannelMapperTest
    {
        [Fact]
        public void ToDto_FromEntity_ReturnsCorrectDto()
        {
            var entity = new ChannelEntity { Id = 1, NumChannel = 123 };
            var result = ChannelMapper.ToDto(entity);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(123, result.Value);
        }

        [Fact]
        public void ToEntity_FromDto_ReturnsCorrectEntity()
        {
            var dto = new ChannelDto { Id = 1, Value = 123 };
            var result = ChannelMapper.ToEntity(dto);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(123, result.NumChannel);
        }
    }
}
