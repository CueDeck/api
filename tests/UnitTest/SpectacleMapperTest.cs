using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;

namespace UnitTest
{
    public class SpectacleMapperTest
    {
        [Fact]
        public void ToDto_FromEntity_ReturnsCorrectDto()
        {
            var entity = new SpectacleEntity
            {
                Id = 1,
                Name = "Spectacle1"
            };

            var result = SpectacleMapper.ToDto(entity);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Spectacle1", result.Name);
        }

        [Fact]
        public void ToEntity_FromDto_ReturnsCorrectEntity()
        {
            var dto = new SpectacleDto
            {
                Id = 1,
                Name = "Spectacle1"
            };

            var result = SpectacleMapper.ToEntity(dto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Spectacle1", result.Name);
        }
    }
}
