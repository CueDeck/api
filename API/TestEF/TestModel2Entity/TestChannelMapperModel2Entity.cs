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
        public void TestToModel()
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
        public void TestToEntity()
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
    }
}
