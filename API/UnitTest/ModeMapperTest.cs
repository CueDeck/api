using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;

namespace UnitTest
{
    public class ModeMapperTest
    {
        [Fact]
        public void ToDto_FromEntity_ReturnsCorrectDto()
        {
            var entity = new ModeEntity { Id = 1, Name = "Mode1" };
            var result = ModeMapper.ToDto(entity);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Mode1", result.Name);
        }

        [Fact]
        public void ToEntity_FromDto_ReturnsCorrectEntity()
        {
            var dto = new ModeDto { Id = 1, Name = "Mode1" };
            var result = ModeMapper.ToEntity(dto);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Mode1", result.Name);
        }
    }
}
