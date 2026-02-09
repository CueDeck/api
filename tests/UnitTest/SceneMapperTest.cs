using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;
using System;
using Model;
using System.Collections.Generic;
using System.Linq;

namespace UnitTest
{
    public class SceneMapperTest
    {
        [Fact]
        public void ToDto_FromEntity_ReturnsCorrectDto()
        {
            var date = new DateTime(2023, 1, 1);
            var entity = new SceneEntity
            {
                Id = 1,
                Name = "Scene1",
                Time = 100,
                FadeIn = 5,
                FadeOut = 5,
                Intensity = 50,
                Date = date
            };

            var result = SceneMapper.ToDto(entity);


            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Scene1", result.Name);
            Assert.Equal(100, result.Time);
            Assert.Equal(5, result.FadeIn);
            Assert.Equal(5, result.FadeOut);
            Assert.Equal(50, result.Intensity);
            Assert.Equal(date, result.Date);
        }

        [Fact]
        public void ToEntity_FromDto_ReturnsCorrectEntity()
        {
            var dateTime = new DateTime(2023, 1, 1);
            var dto = new SceneDto
            {
                Id = 1,
                Name = "Scene1",
                Time = 100,
                FadeIn = 5,
                FadeOut = 5,
                Intensity = 50,
                Date = dateTime
            };

            var result = SceneMapper.ToEntity(dto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Scene1", result.Name);
            Assert.Equal(100, result.Time);
            Assert.Equal(5, result.FadeIn);
            Assert.Equal(5, result.FadeOut);
            Assert.Equal(50, result.Intensity);
            Assert.Equal(dateTime, result.Date);
        }

        [Fact]
        public void ToDto_FromModel_ReturnsCorrectDto()
        {
            var dateOnly = DateOnly.FromDateTime(new DateTime(2024, 2, 2));
            var model = new SceneModel(2, "ModelScene", 200, 10, 10, 75, dateOnly, 7)
            {
                ChannelModels = new HashSet<ChannelModel>(),
                SpectacleFixtureModels = new HashSet<SpectacleFixtureModel>()
            };

            var dto = SceneMapper.ToDto(model);

            Assert.NotNull(dto);
            Assert.Equal(2, dto.Id);
            Assert.Equal("ModelScene", dto.Name);
            Assert.Equal(200, dto.Time);
            Assert.Equal(10, dto.FadeIn);
            Assert.Equal(10, dto.FadeOut);
            Assert.Equal(75, dto.Intensity);
            Assert.Equal(dateOnly.ToDateTime(TimeOnly.MinValue), dto.Date);
            Assert.Empty(dto.Elements);
        }

        [Fact]
        public void ToEntity_FromModel_ReturnsCorrectEntity()
        {
            var dateOnly = DateOnly.FromDateTime(new DateTime(2024, 3, 3));
            var model = new SceneModel(3, "EntityScene", 300, 15, 15, 100, dateOnly, 99)
            {
                ChannelModels = new HashSet<ChannelModel>(),
                SpectacleFixtureModels = new HashSet<SpectacleFixtureModel>()
            };

            var entity = SceneMapper.ToEntity(model);

            Assert.NotNull(entity);
            Assert.Equal(3, entity.Id);
            Assert.Equal("EntityScene", entity.Name);
            Assert.Equal(300, entity.Time);
            Assert.Equal(15, entity.FadeIn);
            Assert.Equal(15, entity.FadeOut);
            Assert.Equal(100, entity.Intensity);
            Assert.Equal(dateOnly.ToDateTime(TimeOnly.MinValue), entity.Date);
            Assert.Equal(99, entity.IdSpectacle);
            Assert.NotNull(entity.Channels);
            Assert.NotNull(entity.SpectacleFixtures);
        }

        [Fact]
        public void ToModel_FromEntity_ReturnsCorrectModel()
        {
            var date = new DateTime(2025, 4, 4);
            var entity = new SceneEntity
            {
                Id = 4,
                Name = "ModelFromEntity",
                Time = 400,
                FadeIn = 20,
                FadeOut = 20,
                Intensity = 10,
                Date = date,
                IdSpectacle = 55,
                Channels = new List<ChannelEntity>(),
                SpectacleFixtures = new List<SpectacleFixtureEntity>()
            };

            var model = SceneMapper.ToModel(entity);

            Assert.NotNull(model);
            Assert.Equal(4, model.Id);
            Assert.Equal("ModelFromEntity", model.Name);
            Assert.Equal(400, model.Time);
            Assert.Equal(20, model.FadeIn);
            Assert.Equal(20, model.FadeOut);
            Assert.Equal(10, model.Intensity);
            Assert.Equal(DateOnly.FromDateTime(date), model.Date);
            Assert.Equal(55, model.IdSpectacle);
            Assert.NotNull(model.ChannelModels);
            Assert.NotNull(model.SpectacleFixtureModels);
        }

        [Fact]
        public void ToModel_FromDto_WithIdSpectacle_AssignsIdSpectacle()
        {
            var dto = new SceneDto
            {
                Id = 5,
                Name = "DtoToModel",
                Time = 500,
                FadeIn = 25,
                FadeOut = 25,
                Intensity = 0,
                Date = new DateTime(2026, 1, 1)
            };

            var model = SceneMapper.ToModel(dto, idSpectacle: 1234);

            Assert.NotNull(model);
            Assert.Equal(5, model.Id);
            Assert.Equal("DtoToModel", model.Name);
            Assert.Equal(500, model.Time);
            Assert.Equal(25, model.FadeIn);
            Assert.Equal(25, model.FadeOut);
            Assert.Equal(0, model.Intensity);
            Assert.Equal(DateOnly.FromDateTime(dto.Date), model.Date);
            Assert.Equal(1234, model.IdSpectacle);
            Assert.NotNull(model.ChannelModels);
            Assert.NotNull(model.SpectacleFixtureModels);
        }

        [Fact]
        public void Mapping_NullInputs_ReturnNull()
        {
            Assert.Null(SceneMapper.ToDto((SceneEntity)null));
            Assert.Null(SceneMapper.ToEntity((SceneDto)null));
            Assert.Null(SceneMapper.ToDto((SceneModel)null));
            Assert.Null(SceneMapper.ToEntity((SceneModel)null));
            Assert.Null(SceneMapper.ToModel((SceneEntity)null));
            Assert.Null(SceneMapper.ToModel((SceneDto)null));
        }

        /*
        [Fact]
        public void SceneMapper_ToDto_ConvertsChannelsAndFixtures()
        {
            var model = new SceneModel(1, "S", 0, 0, 0, 0, DateOnly.FromDateTime(DateTime.Now), 1);
            var channelModel = new ChannelModel(10, Model.ChannelType.DIMMER, false, 255, 1);
            var sfModel = new SpectacleFixtureModel(100, 1, 1, 5); // SpectacleFixture

            model.ChannelModels = new HashSet<ChannelModel> { channelModel };
            model.SpectacleFixtureModels = new HashSet<SpectacleFixtureModel> { sfModel };

            var dto = SceneMapper.ToDto(model);

            Assert.Equal(2, dto.Elements.Count);
            Assert.Contains(dto.Elements, e => e is ChannelDto c && c.Id == 10);
            Assert.Contains(dto.Elements, e => e is FixtureDto f && f.Id == 5); // SF mapped to FixtureDto via SFMapper
        }*/
    }
}