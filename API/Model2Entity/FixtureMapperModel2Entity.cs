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
    public class FixtureMapperModel2Entity
    {
        public Dictionary<FixtureModel, FixtureEntity> mapper = new Dictionary<FixtureModel, FixtureEntity>();

        /// <summary>
        /// Clears all entries from the <c>mapper</c> dictionary.
        /// </summary>
        public void ClenarMapper()
        {
            mapper.Clear();
        }

        /// <summary>
        /// Converts a <see cref="FixtureEntity"/> instance into a corresponding <see cref="FixtureModel"/> instance.
        /// </summary>
        public FixtureModel ToModel(FixtureEntity fixtureEntity)
        {
            FixtureModel fixtureModel;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Value == fixtureEntity);
            if (!existingMapping.Equals(default(KeyValuePair<FixtureModel, FixtureEntity>)))
            {
                fixtureModel = existingMapping.Key;
                fixtureModel.Id = fixtureEntity.Id;
                fixtureModel.Name = fixtureEntity.Name;
                fixtureModel.Reference = fixtureEntity.Reference;
                fixtureModel.Manufacturer = fixtureEntity.Manufacturer;
                fixtureModel.StartingAddress = fixtureEntity.StartingAddress;
                fixtureModel.Channels = fixtureEntity.Channels.Select(c => new ChannelMapperModel2Entity().ToModel(c)).ToList();
            }
            else
            {
                fixtureModel = new FixtureModel
                {
                    Id = fixtureEntity.Id,
                    Name = fixtureEntity.Name,
                    Reference = fixtureEntity.Reference,
                    Manufacturer = fixtureEntity.Manufacturer,
                    StartingAddress = fixtureEntity.StartingAddress,
                    Channels = fixtureEntity.Channels.Select(c => new ChannelMapperModel2Entity().ToModel(c)).ToList()

                };
                mapper.Add(fixtureModel, fixtureEntity);
            }

            return fixtureModel;
        }

        /// <summary>
        /// Converts a <see cref="FixtureModel"/> instance into a corresponding <see cref="FixtureEntity"/> instance.
        /// </summary>
        public FixtureEntity ToEntity(FixtureModel fixtureModel)
        {
            FixtureEntity fixtureEntity;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Key == fixtureModel);
            if (!existingMapping.Equals(default(KeyValuePair<FixtureModel, FixtureEntity>)))
            {
                fixtureEntity = existingMapping.Value;
                fixtureEntity.Id = fixtureModel.Id;
                fixtureEntity.Name = fixtureModel.Name;
                fixtureEntity.Reference = fixtureModel.Reference;
                fixtureEntity.Manufacturer = fixtureModel.Manufacturer;
                fixtureEntity.StartingAddress = fixtureModel.StartingAddress;
                fixtureEntity.Channels = fixtureModel.Channels.Select(c => new ChannelMapperModel2Entity().ToEntity(c)).ToList();
            }
            else
            {
                fixtureEntity = new FixtureEntity
                {
                    Id = fixtureModel.Id,
                    Name = fixtureModel.Name,
                    Reference = fixtureModel.Reference,
                    Manufacturer = fixtureModel.Manufacturer,
                    StartingAddress = fixtureModel.StartingAddress,
                    Channels = fixtureModel.Channels.Select(c => new ChannelMapperModel2Entity().ToEntity(c)).ToList()
                };
                mapper.Add(fixtureModel, fixtureEntity);

            }
            return fixtureEntity;
        }
    }
}
