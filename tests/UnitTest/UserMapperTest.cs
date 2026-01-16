using Xunit;
using RegieMaster.Services.Mappers;
using Entities;
using DTO;
using Model;
using System.Collections.Generic;

namespace UnitTest
{
    public class UserMapperTest
    {
        [Fact]
        public void ToDto_FromEntity_ReturnsCorrectDto()
        {
            var entity = new UserEntity
            {
                Id = 1,
                Email = "test@test.com",
                UserName = "TestUser",
                IsAdmin = true
            };

            var result = UserMapper.ToDto(entity);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("test@test.com", result.Email);
            Assert.Equal("TestUser", result.UserName);
            Assert.True(result.IsAdmin);
        }

        [Fact]
        public void ToEntity_FromDto_ReturnsCorrectEntity()
        {
            var dto = new UserDto
            {
                Id = 1,
                Email = "test@test.com",
                UserName = "TestUser",
                IsAdmin = true
            };

            var result = UserMapper.ToEntity(dto);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("test@test.com", result.Email);
            Assert.Equal("TestUser", result.UserName);
            Assert.Equal("TEST@TEST.COM", result.NormalizedEmail); 
        }
    }
}
