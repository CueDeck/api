using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;
using Model;
using System.Collections.Generic;
using System.Linq;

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

        [Fact]
        public void FixtureMapper_ToDto_ConvertsModes()
        {
            var model = new FixtureModel(1, "F", "M", "R");
            var modeModel = new ModeModel(2, "Mode1", 1);
            model.ModeModels = new HashSet<ModeModel> { modeModel };

            var dto = FixtureMapper.ToDto(model);

            Assert.Single(dto.Elements);
            var modeDto = dto.Elements.First() as ModeDto;
            Assert.NotNull(modeDto);
            Assert.Equal("Mode1", modeDto.Name);
        }

        [Fact]
        public void ToEntity_FromModel_ReturnEntity()
        {
            var model = new FixtureModel(1, "F", "M", "R");
            var result = FixtureMapper.ToEntity(model);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("F", result.Name);
        }

        [Fact]
        public void ToModel_FromEntity_ReturnModel()
        {
            var entity = new FixtureEntity
            {
                Id = 1,
                Name = "Fixture3",
                Manufacturer = "Man3",
                Reference = "Ref3"
            };
            var result = FixtureMapper.ToModel(entity);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Ref3", result.Reference);
        }

        [Fact]
        public void ToModel_FromDto_ReturnModel()
        {
            var dto = new FixtureDto
            {
                Id = 1,
                Name = "Fixture3",
                Manufacturer = "Man3",
                Reference = "Ref3"
            };
            var result = FixtureMapper.ToModel(dto);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Man3", result.Manufacturer);
        }
    }
}
