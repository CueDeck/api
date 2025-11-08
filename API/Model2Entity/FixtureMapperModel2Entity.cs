using DocumentFormat.OpenXml.Office2010.Excel;
using Entities;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model2Entity
{
    class FixtureMapperModel2Entity
    {
        public Dictionary<FixtureModel, FixtureEntity> mapper = new Dictionary<FixtureModel, FixtureEntity>();

        public void ClenarMapper()
        {
            mapper.Clear();
        }

        public FixtureModel ToModel(FixtureEntity fixtureEntity)
        {
            FixtureModel fixtureModel;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Value == fixtureEntity);
            if (!existingMapping.Equals(default(KeyValuePair<FixtureModel, FixtureEntity>)))
            {
                fixtureModel = existingMapping.Key;
                fixtureModel.Id = fixtureEntity.Id;
                fixtureEntity.Name = fixtureModel.Name;
                fixtureEntity.Model = fixtureModel.Model;
                fixtureEntity.Brand = fixtureModel.Brand;
                fixtureEntity.AddressDep = fixtureModel.AddressDep;
            }
            else
            {
                fixtureModel = new FixtureModel
                {
                    Id = fixtureEntity.Id,
                    Name = fixtureEntity.Name,
                    Model = fixtureEntity.Model,
                    Brand = fixtureEntity.Brand,
                    AddressDep = fixtureEntity.AddressDep
                };
                mapper.Add(fixtureModel, fixtureEntity);
            }

            return fixtureModel;
        }

        public FixtureEntity ToEntity(FixtureModel fixtureModel)
        {
            FixtureEntity fixtureEntity;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Key == fixtureModel);
            if (!existingMapping.Equals(default(KeyValuePair<FixtureModel, FixtureEntity>)))
            {
                fixtureEntity = existingMapping.Value;
                fixtureEntity.Id = fixtureModel.Id;
                fixtureEntity.Name = fixtureModel.Name;
                fixtureEntity.Model = fixtureModel.Model;
                fixtureEntity.Brand = fixtureModel.Brand;
                fixtureEntity.AddressDep = fixtureModel.AddressDep;
            }
            else
            {
                fixtureEntity = new FixtureEntity
                {
                    Id = fixtureModel.Id,
                    Name = fixtureModel.Name,
                    Model = fixtureModel.Model,
                    Brand = fixtureModel.Brand,
                    AddressDep = fixtureModel.AddressDep
                };
                mapper.Add(fixtureModel, fixtureEntity);

            }
            return fixtureEntity;
        }
    }
}
