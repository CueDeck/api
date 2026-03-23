using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;
using Model;

namespace UnitTest
{
    public class SpectacleFixtureMapperTest
    {
       [Fact]
        public void SpectacleFixtureMapper_ToModel_CreatesModeModel()
        {
            var entity = new SpectacleFixtureEntity 
            { 
                Id = 1, Address = 1, IdSpectacle = 2, IdMode = 3,
                Mode = new ModeEntity { Id = 3, Name = "M", IdFixture = 10 } 
            };

            var model = SpectacleFixtureMapper.ToModel(entity);
            
            Assert.Single(model.ModeModels);
            Assert.Equal(3, model.ModeModels.First().Id);
        }

        [Fact]
        public void SpectacleFixtureMapper_ToEntity_ResolvesIdMode()
        {
             // Case where IdMode is 0 in model, gets it from ModeModels
             var model = new SpectacleFixtureModel(1, 10, 100, 0);
             model.ModeModels = new HashSet<ModeModel> { new ModeModel(50, "M", 99) };

             var entity = SpectacleFixtureMapper.ToEntity(model);

             Assert.Equal(50, entity.IdMode);
        }

        /*
        [Fact]
        public void SpectacleFixtureMapper_ToDto_PopulatesFixtureInfo()
        {
            var model = new SpectacleFixtureModel(1, 10, 100, 50);
            var mode = new ModeModel(50, "ModeName", 99);
            mode.FixtureModels = new HashSet<FixtureModel> { new FixtureModel(99, "FixName", "Man", "Ref") };
            model.ModeModels = new HashSet<ModeModel> { mode };

            var dto = SpectacleFixtureMapper.ToDto(model);

            Assert.Equal(50, dto.Id);
            Assert.Equal("ModeName", dto.Name);
            Assert.Equal("Man", dto.Manufacturer);
            Assert.Single(dto.Elements); 
        }*/

        [Fact]
        public void SpectacleFixtureMapper_FromDto_NestedModes()
        {
            var dto = new FixtureDto { Id = 10, Address = 5 }; 
            dto.Elements.Add(new ModeDto { Id = 99, Name = "M" });

            var model = SpectacleFixtureMapper.FromDto(dto, 200);

            Assert.Single(model.ModeModels);
            Assert.Equal(99, model.ModeModels.First().Id);
            Assert.Equal(200, model.IdSpectacle);
        }
    }
}
