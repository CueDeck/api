using AutoMapper;
using DTO;
using Entities;
using RegieMaster.Services.Mappers;

namespace UnitTest
{
    public class MappingTests
    {
        private readonly IMapper _mapper;

        public MappingTests()
        {
            var config = new MapperConfiguration(cfg => {
                cfg.AddProfile<MappingProfile>();
            }, null);
            _mapper = config.CreateMapper();
        }

        [Fact]
        public void TestChannelDtoToEntity_InvalidValue_ThrowsException()
        {
            var dto = new ChannelDto
            {
                Id = 1,
                Value = 600, // Invalid value (> 511)
                ChannelType = "GENERIC",
                IsTechnical = false
            };

            // This should ideally NOT throw a 500 in the API, but currently it likely does 
            // because of the ArgumentException in ChannelModel constructor.
            var exception = Record.Exception(() => _mapper.Map<ChannelEntity>(dto));
            
            Assert.NotNull(exception);
            // If it's wrapped by AutoMapper, it might be an AutoMapperMappingException
            Assert.Contains("numChannel value out of range", exception.ToString());
        }

        [Fact]
        public void TestChannelEntityToDto_ValidData_Works()
        {
            var entity = new ChannelEntity
            {
                Id = 1,
                NumChannel = 100,
                Type = ChannelType.GENERIC,
                IsTechnical = true
            };

            var dto = _mapper.Map<ChannelDto>(entity);

            Assert.Equal(1, dto.Id);
            Assert.Equal(100, dto.Value);
            Assert.Equal("GENERIC", dto.ChannelType);
            Assert.True(dto.IsTechnical);
        }
    }
}
