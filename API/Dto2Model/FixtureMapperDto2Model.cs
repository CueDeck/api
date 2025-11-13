using Model;

namespace Dto2Model
{
    class FixtureMapperDto2Model
    {
        public Dictionary<FixtureModel, FixtureDto> mapper = new Dictionary<FixtureModel, FixtureDto>();

        public void ClenarMapper()
        {
            mapper.Clear();
        }

        public FixtureModel ToModel(FixtureDto fixtureEntity)
        {
            FixtureModel fixtureModel;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Value == fixtureDto);
            if (!existingMapping.Equals(default(KeyValuePair<FixtureModel, FixtureDto>)))
            {
                fixtureModel = existingMapping.Key;
                fixtureModel.Id = fixtureDto.Id;
                fixtureModel.Name = fixtureDto.Name;
                fixtureModel.Model = fixtureDto.Model;
                fixtureModel.Brand = fixtureDto.Brand;
                fixtureModel.AddressDep = fixtureDto.AddressDep;
            }
            else
            {
                fixtureModel = new FixtureModel
                {
                    Id = fixtureDto.Id,
                    Name = fixtureDto.Name,
                    Model = fixtureDto.Model,
                    Brand = fixtureDto.Brand,
                    AddressDep = fixtureDto.AddressDep
                };
                mapper.Add(fixtureModel, fixtureDto);
            }

            return fixtureModel;
        }

        public FixtureDto ToEntity(FixtureModel fixtureModel)
        {
            FixtureDto fixtureEntity;
            var existingMapping = mapper.FirstOrDefault(kvp => kvp.Key == fixtureModel);
            if (!existingMapping.Equals(default(KeyValuePair<FixtureModel, FixtureDto>)))
            {
                fixtureDto = existingMapping.Value;
                fixtureDto.Id = fixtureModel.Id;
                fixtureDto.Name = fixtureModel.Name;
                fixtureDto.Model = fixtureModel.Model;
                fixtureDto.Brand = fixtureModel.Brand;
                fixtureDto.AddressDep = fixtureModel.AddressDep;
            }
            else
            {
                fixtureDto = new FixtureDto
                {
                    Id = fixtureModel.Id,
                    Name = fixtureModel.Name,
                    Model = fixtureModel.Model,
                    Brand = fixtureModel.Brand,
                    AddressDep = fixtureModel.AddressDep
                };
                mapper.Add(fixtureModel, fixtureDto);

            }
            return fixtureDto;
        }
    }
}

