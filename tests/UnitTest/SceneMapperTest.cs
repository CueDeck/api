using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;
using System;

namespace UnitTest
{
    public class SceneMapperTest
    {
        [Fact]
        public void ToDto_FromEntity_ReturnsCorrectDto()
        {
            var date = new DateTime(2023, 1, 1);
            var entity = new SceneEntity
            {
                Id = 1,
                Name = "Scene1",
                Time = 100,
                FadeIn = 5,
                FadeOut = 5,
                Intensity = 50,
                Date = date
            };

            var result = SceneMapper.ToDto(entity);


            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Scene1", result.Name);
            Assert.Equal(100, result.Time);
            Assert.Equal(5, result.FadeIn);
            Assert.Equal(5, result.FadeOut);
            Assert.Equal(50, result.Intensity);
            Assert.Equal(date, result.Date);
        }

        [Fact]
        public void ToEntity_FromDto_ReturnsCorrectEntity()
        {
            var dateTime = new DateTime(2023, 1, 1);
            var dto = new SceneDto
            {
                Id = 1,
                Name = "Scene1",
                Time = 100,
                FadeIn = 5,
                FadeOut = 5,
                Intensity = 50,
                Date = dateTime
            };

            var result = SceneMapper.ToEntity(dto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Scene1", result.Name);
            Assert.Equal(100, result.Time);
            Assert.Equal(5, result.FadeIn);
            Assert.Equal(5, result.FadeOut);
            Assert.Equal(50, result.Intensity);
            Assert.Equal(dateTime, result.Date);
        }
    }
}
