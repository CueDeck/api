using Entities;
using Model2Entity;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEF.TestModel2Entity
{
    public class TestChannelMapperModel2Entity
    {

        [Fact]
        public void TestToModelChannel()
        {
            var mapper = new ChannelMapperModel2Entity();
            var entity = new ChannelEntity
            {
                IdFixture = 42,
                NumCanal = 7,
                Value = 128,
                Type = Entities.ChannelType.RED,
                IsTechnical = true
            };

            var model = mapper.ToModel(entity);

            Assert.NotNull(model);
            Assert.Equal(entity.IdFixture, model.IdFixture);
            Assert.Equal(entity.NumCanal, model.NumCanal);
            Assert.Equal(entity.Value, model.Value);
            Assert.Equal(Model.ChannelType.RED, model.Type); 
            Assert.Equal(entity.IsTechnical, model.IsTechnical);
        }

        [Fact]
        public void TestToEntityChannel()
        {
            var mapper = new ChannelMapperModel2Entity();
            var model = new ChannelModel
            {
                IdFixture = 42,
                NumCanal = 7,
                Value = 128,
                Type = Model.ChannelType.RED,
                IsTechnical = true
            };

            var entity = mapper.ToEntity(model);

            Assert.NotNull(entity);
            Assert.Equal(model.IdFixture, entity.IdFixture);
            Assert.Equal(model.NumCanal, entity.NumCanal);
            Assert.Equal(model.Value, entity.Value);
            Assert.Equal(Entities.ChannelType.RED, entity.Type);
            Assert.Equal(model.IsTechnical, entity.IsTechnical);
        }

        [Fact]
        public void TestToModelFixture()
        {
            var channelEntity = new ChannelEntity
            {
                IdFixture = 1,
                NumCanal = 1,
                Value = 255,
                Type = Entities.ChannelType.RED,
                IsTechnical = false
            };

            var fixtureEntity = new FixtureEntity
            {
                Id = 10,
                Name = "TestFixture",
                Reference = "REF-001",
                Manufacturer = "TestManufacturer",
                StartingAddress = 100,
                Channels = new List<ChannelEntity> { channelEntity }
            };

            var mapper = new FixtureMapperModel2Entity();
            var model = mapper.ToModel(fixtureEntity);

            Assert.NotNull(model);
            Assert.Equal(fixtureEntity.Id, model.Id);
            Assert.Equal(fixtureEntity.Name, model.Name);
            Assert.Equal(fixtureEntity.Reference, model.Reference);
            Assert.Equal(fixtureEntity.Manufacturer, model.Manufacturer);
            Assert.Equal(fixtureEntity.StartingAddress, model.StartingAddress);
            Assert.NotNull(model.Canals);
            Assert.Single(model.Canals);
            Assert.Equal(channelEntity.NumCanal, model.Canals.First().NumCanal);
        }

        [Fact]
        public void TestToEntityFixture()
        {
            var channelModel = new ChannelModel
            {
                IdFixture = 1,
                NumCanal = 1,
                Value = 255,
                Type = Model.ChannelType.RED,
                IsTechnical = false
            };

            var fixtureModel = new FixtureModel
            {
                Id = 10,
                Name = "TestFixture",
                Reference = "REF-001",
                Manufacturer = "TestManufacturer",
                StartingAddress = 100,
                Canals = new List<ChannelModel> { channelModel }
            };

            var mapper = new FixtureMapperModel2Entity();
            var entity = mapper.ToEntity(fixtureModel);

            Assert.NotNull(entity);
            Assert.Equal(fixtureModel.Id, entity.Id);
            Assert.Equal(fixtureModel.Name, entity.Name);
            Assert.Equal(fixtureModel.Reference, entity.Reference);
            Assert.Equal(fixtureModel.Manufacturer, entity.Manufacturer);
            Assert.Equal(fixtureModel.StartingAddress, entity.StartingAddress);
            Assert.NotNull(entity.Channels);
            Assert.Single(entity.Channels);
            Assert.Equal(channelModel.NumCanal, entity.Channels.First().NumCanal);
        }

    }
}
