using DTO;
using Model;

namespace Dto2Model
{
    class FixtureMapperDto2Model
    {
        public Dictionary<FixtureModel, FixtureDTO> mapper = new Dictionary<FixtureModel, FixtureDTO>();


        /// <summary>
        /// Clears all entries from the <c>mapper</c> dictionary.
        /// </summary>
        public void ClenarMapper()
        {
            mapper.Clear();
        }

        /// <summary>
        /// Converts a <see cref="FixtureDTO"/> instance into a corresponding <see cref="FixtureModel"/> instance.
        /// </summary>
        public FixtureModel ToModel(FixtureDTO fixtureDto)
        {
            FixtureModel fixtureModel;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Value == fixtureDto);
            if (!existingMapping.Equals(default(KeyValuePair<FixtureModel, FixtureDTO>)))
            {
                fixtureModel = existingMapping.Key;
                fixtureModel.Id = fixtureDto.Id;
                fixtureModel.Name = fixtureDto.Name;
                fixtureModel.Reference = fixtureDto.Reference;
                fixtureModel.Manufacturer = fixtureDto.Manufacturer;
                fixtureModel.StartingAddress = fixtureDto.StartingAddress;
                fixtureModel.Channels = fixtureDto.Channels.Select(c => new ChannelMapperDTO2Model().ToModel(c)).ToList();
            }
            else
            {
                fixtureModel = new FixtureModel
                {
                    Id = fixtureDto.Id,
                    Name = fixtureDto.Name,
                    Reference = fixtureDto.Reference,
                    Manufacturer = fixtureDto.Manufacturer,
                    StartingAddress = fixtureDto.StartingAddress,
                    Channels = fixtureDto.Channels.Select(c => new ChannelMapperDTO2Model().ToModel(c)).ToList()
                };
                mapper.Add(fixtureModel, fixtureDto);
            }

            return fixtureModel;
        }


        /// <summary>
        /// Converts a <see cref="FixtureModel"/> instance into a corresponding <see cref="FixtureDTO"/> instance.
        /// </summary>
        public FixtureDTO ToDTO(FixtureModel fixtureModel)
        {
            FixtureDTO fixtureDto;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Key == fixtureModel);
            if (!existingMapping.Equals(default(KeyValuePair<FixtureModel, FixtureDTO>)))
            {
                fixtureDto = existingMapping.Value;
                fixtureDto.Id = fixtureModel.Id;
                fixtureDto.Name = fixtureModel.Name;
                fixtureDto.Reference = fixtureModel.Reference;
                fixtureDto.Manufacturer = fixtureModel.Manufacturer;
                fixtureDto.StartingAddress = fixtureModel.StartingAddress;
                fixtureDto.Channels = new System.Collections.ObjectModel.Collection<ChannelDTO>(fixtureModel.Channels.Select(c => new ChannelMapperDTO2Model().ToDTO(c)).ToList());
            }
            else
            {
                fixtureDto = new FixtureDTO
                {
                    Id = fixtureModel.Id,
                    Name = fixtureModel.Name,
                    Reference = fixtureModel.Reference,
                    Manufacturer = fixtureModel.Manufacturer,
                    StartingAddress = fixtureModel.StartingAddress
                };
                mapper.Add(fixtureModel, fixtureDto);

            }
            return fixtureDto;
        }
    }
}

