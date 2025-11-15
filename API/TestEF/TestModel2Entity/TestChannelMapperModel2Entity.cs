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
                NumChannel = 7,
                Value = 128,
                Type = Entities.ChannelType.RED,
                Technical = true
            };

            var model = mapper.ToModel(entity);

            Assert.NotNull(model);
            Assert.Equal(entity.IdFixture, model.IdFixture);
            Assert.Equal(entity.NumChannel, model.NumCanal);
            Assert.Equal(entity.Value, model.Value);
            Assert.Equal(Model.ChannelType.RED, model.Type); 
            Assert.Equal(entity.Technical, model.IsTechnical);
        }
    }
}
