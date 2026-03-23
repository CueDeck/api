using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;
using Model;
using System.Collections.Generic;
using System.Linq;
using System;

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

        [Fact]
        public void SpectacleMapper_ToDto_ConvertsChildren()
        {
            var model = new SpectacleModel(1, "Spec");
            model.SceneModels = new HashSet<SceneModel> { new SceneModel(1, "S", 0, 0, 0, 0, DateOnly.FromDateTime(DateTime.Now), 1) };
            model.SequenceModels = new HashSet<SequenceModel> { new SequenceModel(2, "Seq", DateOnly.MinValue, DateOnly.MinValue, 1) };
            model.SpectacleFixtureModels = new HashSet<SpectacleFixtureModel> { new SpectacleFixtureModel(3, 1, 1, 10) };

            var dto = SpectacleMapper.ToDto(model);

            Assert.Equal(3, dto.Elements.Count);
            Assert.Contains(dto.Elements, e => e is SceneDto);
            Assert.Contains(dto.Elements, e => e is SequenceDto);
            Assert.Contains(dto.Elements, e => e is FixtureDto);
        }

        [Fact]
        public void SpectacleMapper_ToEntity_EnsuresAssociationIds()
        {
            var model = new SpectacleModel(100, "Spec");
            var scene = new SceneModel(1, "S", 0, 0, 0, 0, DateOnly.FromDateTime(DateTime.Now), 999);
            var sf = new SpectacleFixtureModel(2, 1, 999, 10);

            model.SceneModels = new HashSet<SceneModel> { scene };
            model.SpectacleFixtureModels = new HashSet<SpectacleFixtureModel> { sf };

            var entity = SpectacleMapper.ToEntity(model);

            Assert.Single(entity.Scenes);
            Assert.Equal(100, entity.Scenes.First().IdSpectacle);

            Assert.Single(entity.SpectacleFixtures);
            Assert.Equal(100, entity.SpectacleFixtures.First().IdSpectacle);
        }

        [Fact]
        public void SpectacleMapper_ToEntity_SetsSequencePlace()
        {
            var model = new SpectacleModel(1, "S");
            var seq1 = new SequenceModel(10, "Seq1", DateOnly.MinValue, DateOnly.MinValue, 1);
            var seq2 = new SequenceModel(20, "Seq2", DateOnly.MinValue, DateOnly.MinValue, 1);
            model.SequenceModels = new HashSet<SequenceModel> { seq1, seq2 };

            var entity = SpectacleMapper.ToEntity(model);

            Assert.Equal(2, entity.SequenceSpectacles.Count);
            Assert.Contains(entity.SequenceSpectacles, ss => ss.Place > 0);
        }

        [Fact]
        public void SpectacleMapper_ToDto_NullEntity_Throws()
        {
            SpectacleEntity entity = null!;
            Assert.Throws<ArgumentNullException>(() => SpectacleMapper.ToDto(entity));
        }

        [Fact]
        public void SpectacleMapper_ToEntity_NullDto_Throws()
        {
            SpectacleDto dto = null!;
            Assert.Throws<ArgumentNullException>(() => SpectacleMapper.ToEntity(dto));
        }

        [Fact]
        public void SpectacleMapper_ToDto_Model_MapsElements()
        {
            var model = new SpectacleModel(1, "Spec");
            var scene = new SceneModel(2, "SceneA", 0, 0, 0, 0, DateOnly.FromDateTime(DateTime.Now), 1);
            var sequence = new SequenceModel(3, "SeqA", DateOnly.MinValue, DateOnly.MinValue, 1);
            var fixture = new SpectacleFixtureModel(4, 10, 1, 0);

            model.SceneModels = new HashSet<SceneModel> { scene };
            model.SequenceModels = new HashSet<SequenceModel> { sequence };
            model.SpectacleFixtureModels = new HashSet<SpectacleFixtureModel> { fixture };

            var dto = SpectacleMapper.ToDto(model);

            Assert.Contains(dto.Elements, e => e is SceneDto s && s.Id == 2 && s.Name == "SceneA");
            Assert.Contains(dto.Elements, e => e is SequenceDto q && q.Id == 3 && q.Name == "SeqA");
            Assert.Contains(dto.Elements, e => e is FixtureDto f && f.Id == 4);
        }

        [Fact]
        public void SpectacleMapper_ToModel_Dto_MapsElementsAndSetsSpectacleId()
        {
            var dto = new SpectacleDto { Id = 11, Name = "SpecDto" };
            dto.Elements.Add(new SceneDto { Id = 21, Name = "SceneDto" });
            dto.Elements.Add(new SequenceDto { Id = 22, Name = "SeqDto" });
            dto.Elements.Add(new FixtureDto { Id = 23, Address = 55 });

            var model = SpectacleMapper.ToModel(dto);

            Assert.Contains(model.SceneModels, s => s.Id == 21 && s.IdSpectacle == model.Id);
            Assert.Contains(model.SequenceModels, s => s.Id == 22 && s.IdSpectacle == model.Id);
            Assert.Contains(model.SpectacleFixtureModels, f => f.Id == 23 && f.IdSpectacle == model.Id);
        }

        [Fact]
        public void SpectacleMapper_ToModel_Entity_FiltersNullSequenceEntries()
        {
            var seqWith = new SequenceEntity
            {
                Id = 30,
                Name = "HasSeq",
                DateCreation = DateOnly.MinValue,
                DateLastModification = DateOnly.MinValue
            };

            var entity = new SpectacleEntity
            {
                Id = 12,
                Name = "SpecEntity",
                SequenceSpectacles = new List<SequenceSpectacleEntity>
                {
                    new SequenceSpectacleEntity { Sequence = null! },
                    new SequenceSpectacleEntity { Sequence = seqWith }
                },
                Scenes = new List<SceneEntity>(),
                SpectacleFixtures = new List<SpectacleFixtureEntity>(),
                Users = new List<UserEntity>()
            };

            var model = SpectacleMapper.ToModel(entity);

            Assert.Single(model.SequenceModels);
            Assert.Equal(30, model.SequenceModels.First().Id);
        }

        [Fact]
        public void SpectacleMapper_ToDto_Model_Null_Throws()
        {
            SpectacleModel model = null!;
            Assert.Throws<ArgumentNullException>(() => SpectacleMapper.ToDto(model));
        }

        [Fact]
        public void SpectacleMapper_ToEntity_Model_Null_Throws()
        {
            SpectacleModel model = null!;
            Assert.Throws<ArgumentNullException>(() => SpectacleMapper.ToEntity(model));
        }

    }
}
