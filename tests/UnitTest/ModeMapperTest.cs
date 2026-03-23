using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;
using Model;
using Shared;
using System.Collections.Generic;
using System.Linq;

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

        [Fact]
        public void ModeMapper_ToDto_ConvertsChannels()
        {
            var model = new ModeModel(1, "M", 10);
            var chan = new ChannelModel(1, ChannelType.DIMMER, false, 0, 1);
            model.ChannelModels = new HashSet<ChannelModel> { chan };

            var dto = ModeMapper.ToDto(model);
            
            Assert.Single(dto.Elements);
            Assert.IsType<ChannelDto>(dto.Elements.First());
        }

        [Fact]
        public void ModeMapper_ToModel_Entity_PopulatesFixtureModel()
        {
            var entity = new ModeEntity { Id = 1, Name = "Mode", IdFixture = 5 };
            entity.Fixture = new FixtureEntity { Id = 5, Name = "Fix", Manufacturer = "M", Reference = "R" };

            var model = ModeMapper.ToModel(entity);

            Assert.NotNull(model.FixtureModels);
            Assert.Single(model.FixtureModels);
            Assert.Equal("Fix", model.FixtureModels.First().Name);
        }
    }
}
