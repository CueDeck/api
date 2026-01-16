using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;

namespace UnitTest
{
    public class FixtureMapperTest
    {
        [Fact]
        public void ToDto_FromEntity_ReturnsCorrectDto()
        {
            var entity = new FixtureEntity
            {
                Id = 1,
                Name = "Fixture1",
                Manufacturer = "Man1",
                Reference = "Ref1"
            };

            var result = FixtureMapper.ToDto(entity);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Fixture1", result.Name);
            Assert.Equal("Man1", result.Manufacturer);
            Assert.Equal("Ref1", result.Reference);
        }

        [Fact]
        public void ToEntity_FromDto_ReturnsCorrectEntity()
        {
            var dto = new FixtureDto
            {
                Id = 1,
                Name = "Fixture1",
                Manufacturer = "Man1",
                Reference = "Ref1"
            };

            var result = FixtureMapper.ToEntity(dto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Fixture1", result.Name);
            Assert.Equal("Man1", result.Manufacturer);
            Assert.Equal("Ref1", result.Reference);
        }
    }
}
