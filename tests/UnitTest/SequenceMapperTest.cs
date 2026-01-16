using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;
using System;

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
    }
}
