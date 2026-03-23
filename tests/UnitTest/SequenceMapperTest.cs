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
    public class SequenceMapperTest
    {
        [Fact]
        public void ToDto_FromEntity_ReturnsCorrectDto()
        {
            var date = new DateOnly(2023, 1, 1);
            var entity = new SequenceEntity
            {
                Id = 1,
                Name = "Sequence1",
                DateCreation = date,
                DateLastModification = date
            };

            var result = SequenceMapper.ToDto(entity);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Sequence1", result.Name);
            Assert.Equal(date.ToDateTime(TimeOnly.MinValue), result.CreationDate);
            Assert.Equal(date.ToDateTime(TimeOnly.MinValue), result.LastModifiedDate);
        }

        [Fact]
        public void ToEntity_FromDto_ReturnsCorrectEntity()
        {
            var dateTime = new DateTime(2023, 1, 1);
            var dto = new SequenceDto
            {
                Id = 1,
                Name = "Sequence1",
                CreationDate = dateTime,
                LastModifiedDate = dateTime
            };

            var result = SequenceMapper.ToEntity(dto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Sequence1", result.Name);
            Assert.Equal(DateOnly.FromDateTime(dateTime), result.DateCreation);
            Assert.Equal(DateOnly.FromDateTime(dateTime), result.DateLastModification);
        }

        [Fact]
        public void SequenceMapper_ToDto_ConvertsScenes()
        {
            var model = new SequenceModel(1, "Seq", DateOnly.MinValue, DateOnly.MinValue, 1);
            var sceneModel = new SceneModel(2, "Scene1", 0, 0, 0, 0, DateOnly.FromDateTime(DateTime.Now), 1);
            model.SceneModels = new HashSet<SceneModel> { sceneModel };

            var dto = SequenceMapper.ToDto(model);

            Assert.Single(dto.Elements);
            Assert.Contains(dto.Elements, e => e is SceneDto s && s.Name == "Scene1");
        }

        [Fact]
        public void SequenceMapper_ToEntity_ClassifiesScenes()
        {
            var model = new SequenceModel(1, "Seq", DateOnly.MinValue, DateOnly.MinValue, 1);
            var scene1 = new SceneModel(10, "S1", 0, 0, 0, 0, DateOnly.FromDateTime(DateTime.Now), 1);
            var scene2 = new SceneModel(20, "S2", 0, 0, 0, 0, DateOnly.FromDateTime(DateTime.Now), 1);
            model.SceneModels = new HashSet<SceneModel> { scene1, scene2 };

            var entity = SequenceMapper.ToEntity(model);

            Assert.Equal(2, entity.SequenceScenes.Count);
            var first = entity.SequenceScenes.First();
            Assert.Equal(0, first.Classify); 
        }

        /*
        [Fact]
        public void SequenceMapper_ToModel_Entity_FiltersNullScenes()
        {
            var entity = new SequenceEntity { Id = 1, Name = "Seq" };
            
            var validSS = new SequenceSceneEntity { Scene = new SceneEntity { Id = 10, Name = "Valid" } };
            var invalidSS = new SequenceSceneEntity { Scene = null! };

            entity.SequenceScenes = new List<SequenceSceneEntity> { validSS, invalidSS };

            var model = SequenceMapper.ToModel(entity);

            Assert.Single(model.SceneModels);
            Assert.Equal("Valid", model.SceneModels.First().Name);
        }*/

        [Fact]
        public void SequenceMapper_ToModel_Dto_MapsScenes()
        {
            var dto = new SequenceDto { Id = 1, Name = "Seq", CreationDate = DateTime.Now, LastModifiedDate = DateTime.Now };
            var sceneDto = new SceneDto { Id = 10, Name = "S" };
            dto.Elements.Add(sceneDto);

            var model = SequenceMapper.ToModel(dto, idSpectacle: 99);

            Assert.Single(model.SceneModels);
            var sm = model.SceneModels.First();
            Assert.Equal(99, sm.IdSpectacle);
        }

        // Added tests start here (line ~114)

        [Fact]
        public void SequenceMapper_ToDto_NullEntity_ReturnsNull()
        {
            SequenceEntity entity = null!;
            var dto = SequenceMapper.ToDto(entity);
            Assert.Null(dto);
        }

        [Fact]
        public void SequenceMapper_ToEntity_NullDto_ReturnsNull()
        {
            SequenceDto dto = null!;
            var entity = SequenceMapper.ToEntity(dto);
            Assert.Null(entity);
        }

        [Fact]
        public void SequenceMapper_ToModel_Entity_MapsSpectacleId()
        {
            var entity = new SequenceEntity
            {
                Id = 1,
                Name = "Seq",
                SequenceSpectacles = new List<SequenceSpectacleEntity>
                {
                    new SequenceSpectacleEntity { IdSpectacle = 42 }
                },
                SequenceScenes = new List<SequenceSceneEntity>()
            };

            var model = SequenceMapper.ToModel(entity);

            Assert.Equal(42, model.IdSpectacle);
        }

        [Fact]
        public void SequenceMapper_ToModel_Entity_MapsScenes()
        {
            var sceneEntity = new SceneEntity
            {
                Id = 10,
                Name = "Sc1",
                Time = 30,
                FadeIn = 2,
                FadeOut = 3,
                Intensity = 75,
                Date = DateTime.Now
            };

            var seqScene = new SequenceSceneEntity
            {
                Scene = sceneEntity
            };

            var entity = new SequenceEntity
            {
                Id = 2,
                Name = "SeqWithScenes",
                SequenceScenes = new List<SequenceSceneEntity> { seqScene },
                SequenceSpectacles = new List<SequenceSpectacleEntity>()
            };

            var model = SequenceMapper.ToModel(entity);

            Assert.Single(model.SceneModels);
            var sm = model.SceneModels.First();
            Assert.Equal("Sc1", sm.Name);
            Assert.Equal(10, sm.Id);
        }

        [Fact]
        public void SequenceMapper_ToEntity_FromModel_SetsIdSequenceAndClassify()
        {
            var model = new SequenceModel(5, "Seq", DateOnly.MinValue, DateOnly.MinValue, 0);
            var s1 = new SceneModel(1, "A", 0, 0, 0, 0, DateOnly.FromDateTime(DateTime.Now), 0);
            var s2 = new SceneModel(2, "B", 0, 0, 0, 0, DateOnly.FromDateTime(DateTime.Now), 0);
            model.SceneModels = new HashSet<SceneModel> { s1, s2 };

            var entity = SequenceMapper.ToEntity(model);

            Assert.Equal(2, entity.SequenceScenes.Count);
            Assert.All(entity.SequenceScenes, ss => Assert.Equal(model.Id, ss.IdSequence));
            Assert.Contains(entity.SequenceScenes, ss => ss.Classify == 0);
            Assert.Contains(entity.SequenceScenes, ss => ss.Classify == 1);
        }
    }
}