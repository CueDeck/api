using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;
using Model;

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

        [Fact]
        public void ToDto_FromModel_ReturnsCorrectDto()
        {
            var model = new ChannelModel(1, Model.ChannelType.AMBER, false, 3, 2);
            var result = ChannelMapper.ToDto(model);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.False(result.IsTechnical);
        }

        [Fact]
        public void ToEntity_FromModel_ReturnsCorrectEntity()
        {
            var model = new ChannelModel(1, Model.ChannelType.AMBER, false, 3, 2);
            var result = ChannelMapper.ToEntity(model);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(3, result.NumChannel);
        }

        [Fact]
        public void ToModel_FromEntity_ReturnsCorrectModel()
        {
            var entity = new ChannelEntity { Id = 1, NumChannel = 123 };
            var result = ChannelMapper.ToModel(entity);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(123, result.NumChannel);
        }

        [Fact]
        public void ToModel_FromDto_ReturnsCorrectModel()
        {
            var dto = new ChannelDto { Id = 1, Value = 42 };
            var result = ChannelMapper.ToModel(dto);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(42, result.NumChannel);
        }
    }
}
